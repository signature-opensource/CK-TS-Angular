using CK.AppIdentity;
using CK.Core;
using CK.Setup;
using CK.Testing;
using CK.TS.Angular.Engine;
using CK.TypeScript;
using NUnit.Framework;
using Shouldly;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using static CK.Testing.MonitorTestHelper;

namespace CK.TS.Angular.Tests;

// An option of the "NgApp" client feature (like the "DesktopNgApp" of CK.AppHost.DesktopNgApp): a key of its section.
[PartyClientFeatureOption( "TestWindow" )]
public sealed class TestWindowOption : IPartyComponentOption<NgAppClientFeature>
{
}

[TestFixture]
public class NgAppAppBuilderContributorTests
{
    // The appJson is the "AppIdentity" section of the App.
    static (AppBuilderContext Context, bool Success) Contribute( string appJson )
    {
        var engine = new EngineConfiguration();
        var section = ImmutableConfigurationSection.CreateFromJson( "ckonf:Apps", "Front", $$"""{ "AppIdentity": {{appJson}} }""" );
        var app = new AppConfiguration( "Front", TestHelper.TestProjectFolder, TestHelper.TestProjectFolder, section, engine.FirstBinPath );
        app.ConfigurableTypes = [typeof( TypeScriptClientFeature ), typeof( NgAppClientFeature )];
        var context = new AppBuilderContext( engine, [app] );
        var appIdentity = new AppIdentityAppBuilderContributor();
        var clients = new PartyClientAppBuilderContributor( appIdentity );
        var success = appIdentity.Contribute( TestHelper.Monitor, context );
        success &= clients.Contribute( TestHelper.Monitor, context );
        success &= new TypeScriptAppBuilderContributor( clients ).Contribute( TestHelper.Monitor, context );
        success &= new NgAppAppBuilderContributor( clients ).Contribute( TestHelper.Monitor, context );
        return (context, success);
    }

    [Test]
    public void the_web_build_of_an_Angular_client_is_burnt()
    {
        var (context, success) = Contribute( """
            {
              "FullName": "Sample/$Front",
              "Local": {
                "PartyClient": {
                  "App": { "TypeScript": true, "NgApp": { "RequestPath": "/", "DevServerPort": 4200 } },
                  "MiniApp": { "TypeScript": { "ActiveCultures": [ "en", "fr" ] }, "NgApp": { "DevServerPort": 4201 } },
                  "Lib": { "TypeScript": true }
                }
              }
            }
            """ );
        success.ShouldBeTrue();
        // The web build is burnt (the engine reads it: see the_clients_that_declare_NgApp_are_client_applications_Async).
        context.Apps[0].CompileValues.ShouldContain( "AppIdentity:Local:PartyClient:App:NgApp:RequestPath" );
        context.Apps[0].CompileValues.ShouldContain( "AppIdentity:Local:PartyClient:MiniApp:NgApp:DevServerPort" );
    }

    [TestCase( """{ "NgApp": { "DevServerPort": 4200 } }""", "requires \"TypeScript\": add \"TypeScript\": true" )]
    [TestCase( """{ "TypeScript": true, "NgApp": { "RequestPath": "app" } }""", "must start with a '/'." )]
    [TestCase( """{ "TypeScript": true, "NgApp": { "DevServerPort": 70000 } }""", "is not a port." )]
    [TestCase( """{ "TypeScript": true, "NgApp": { "DevServerPort": "many" } }""", "DevServerPort" )]
    public void invalid_clients_are_build_errors( string client, string expected )
    {
        using( TestHelper.Monitor.CollectTexts( out var texts ) )
        {
            var (_, success) = Contribute( $$"""{ "FullName": "Sample/$Front", "Local": { "PartyClient": { "App": {{client}} } } }""" );
            success.ShouldBeFalse();
            texts.ShouldContain( t => t.Contains( expected ), $"Expected: {expected}" );
        }
    }

    [Test]
    public void two_clients_cannot_have_the_same_request_path()
    {
        using( TestHelper.Monitor.CollectTexts( out var texts ) )
        {
            var (_, success) = Contribute( """
                {
                  "FullName": "Sample/$Front",
                  "Local": { "PartyClient": {
                    "App": { "TypeScript": true, "NgApp": { "RequestPath": "/mini-app", "DevServerPort": 4200 } },
                    "MiniApp": { "TypeScript": true, "NgApp": { "DevServerPort": 4201 } } } }
                }
                """ );
            success.ShouldBeFalse();
            texts.ShouldContain( t => t.Contains( "have the same request path '/mini-app'." ) );
        }
    }

    // An engine run with the "NgApp" driver only (no CKGenAppModule: no Angular generation) and TypeScript clients
    // ("IntegrationMode": "None"), with their "NgApp" section (or value) if any.
    static EngineConfiguration CreateClientsConfiguration( NormalizedPath projectPath, params (string Name, string? NgApp)[] clients )
    {
        var configuration = TestHelper.CreateDefaultEngineConfiguration();
        configuration.FirstBinPath.ProjectPath = projectPath;
        configuration.FirstBinPath.GenerateSourceFiles = false;
        configuration.FirstBinPath.Types.Add( typeof( NgAppClientFeatureDriver ) );
        foreach( var (name, ngApp) in clients )
        {
            var ts = configuration.FirstBinPath.EnsureTypeScriptClient( name );
            ts["IntegrationMode"] = "None";
            ts["InstallYarn"] = "None";
            ts["AutoInstallJest"] = false;
            if( ngApp != null ) ((JsonObject)ts.Parent!)["NgApp"] = JsonNode.Parse( ngApp );
        }
        return configuration;
    }

    [Test]
    public async Task the_clients_that_declare_NgApp_are_client_applications_Async()
    {
        var projectPath = TestHelper.CleanupFolder( TestHelper.GetTypeScriptGeneratedOnlyTargetProjectPath() );
        var configuration = CreateClientsConfiguration( projectPath,
                                                        ("App", """{ "RequestPath": "/", "DevServerPort": 4200 }"""),
                                                        ("MiniApp", """{ "DevServerPort": 4201 }"""),
                                                        // A TypeScript client without framework is not a client application.
                                                        ("Lib", null),
                                                        ("Off", "false") );
        await configuration.RunSuccessfullyAsync();
        // The client applications that the publication of the host builds: the default one ("/") is the last one.
        var props = File.ReadAllText( projectPath.Combine( "$StObjGen/Clients.props" ) );
        props.ShouldContain( "Name=\"MiniApp\"" );
        props.IndexOf( "Name=\"MiniApp\"" ).ShouldBeLessThan( props.IndexOf( "Name=\"App\"" ) );
        props.ShouldNotContain( "Lib" );
        props.ShouldNotContain( "Off" );
    }

    [Test]
    public async Task the_options_of_NgApp_are_keys_of_its_section_Async()
    {
        var projectPath = TestHelper.CleanupFolder( TestHelper.GetTypeScriptGeneratedOnlyTargetProjectPath() );
        var configuration = CreateClientsConfiguration( projectPath, ("App", """{ "RequestPath": "/", "DevServerPort": 4200, "TestWindow": true }""") );
        configuration.FirstBinPath.Types.Add( typeof( TestWindowOption ) );
        await configuration.RunSuccessfullyAsync();
    }

    [Test]
    public async Task the_engine_checks_the_web_builds_Async()
    {
        var projectPath = TestHelper.CleanupFolder( TestHelper.GetTypeScriptGeneratedOnlyTargetProjectPath() );
        // "/mini-app" is the default request path of "MiniApp".
        await CreateClientsConfiguration( projectPath,
                                          ("App", """{ "RequestPath": "/mini-app", "DevServerPort": 4200 }"""),
                                          ("MiniApp", """{ "DevServerPort": 4201 }""") )
                .GetFailedAutomaticServicesAsync( "The TypeScript clients 'App', 'MiniApp' of App 'First' have the same request path \"/mini-app\"." );
        await CreateClientsConfiguration( projectPath, ("App", "true") )
                .GetFailedAutomaticServicesAsync( "The TypeScript client 'App' is a client application: it requires a DevServerPort (between 1 and 65535)." );
    }
}
