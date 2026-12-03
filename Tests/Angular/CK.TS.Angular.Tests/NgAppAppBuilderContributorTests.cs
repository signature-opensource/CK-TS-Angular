using CK.Core;
using CK.Setup;
using CK.TS.Angular.Engine;
using CK.TypeScript;
using NUnit.Framework;
using Shouldly;
using System.Linq;
using static CK.Testing.MonitorTestHelper;

namespace CK.TS.Angular.Tests;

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
        var typeScript = new TypeScriptAppBuilderContributor( clients );
        success &= typeScript.Contribute( TestHelper.Monitor, context );
        success &= new NgAppAppBuilderContributor( clients, typeScript ).Contribute( TestHelper.Monitor, context );
        return (context, success);
    }

    [Test]
    public void the_web_build_of_an_Angular_client_completes_its_TypeScript_configuration()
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
        var head = context.EngineConfiguration.FirstBinPath.FindAspect<TypeScriptBinPathAspectConfiguration>().ShouldNotBeNull();
        var all = head.AllConfigurations.Cast<TypeScriptBinPathAspectConfiguration>().ToDictionary( c => c.Name! );
        all["App"].Kind.ShouldBe( ClientKind.DefaultApp );
        all["App"].RequestPath.ShouldBe( "/" );
        all["App"].DevServerPort.ShouldBe( 4200 );
        all["MiniApp"].Kind.ShouldBe( ClientKind.App );
        all["MiniApp"].RequestPath.ShouldBe( "/mini-app" );
        all["MiniApp"].DevServerPort.ShouldBe( 4201 );
        // A TypeScript client without framework is not a client application.
        all["Lib"].Kind.ShouldBe( ClientKind.None );
        // The web build is burnt.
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
}
