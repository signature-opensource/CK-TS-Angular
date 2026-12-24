using CK.AppIdentity;
using CK.Core;
using CK.TypeScript;
using System.Diagnostics;

namespace CK.TS.Angular;

/// <summary>
/// The "NgApp" client feature: the client is an Angular application, the TypeScript framework of the client
/// (<see cref="ITypeScriptFramework"/>) and its web build (<see cref="IWebAppBuild"/>: the Angular builder's output,
/// "ng serve"). It requires the "TypeScript" feature of the client (<see cref="TypeScriptClientFeature"/>: its project).
/// Its model is its web build (<see cref="NgAppConfiguration"/>: the request path, the dev server port).
/// <para>
/// Its space is <see cref="INgAppSpaceKindAttribute"/>: a client that declares it chooses its Angular packages and
/// components (its <c>"Types"</c>).
/// </para>
/// </summary>
[PartyClientFeature( "NgApp", Space = typeof( INgAppSpaceKindAttribute ) )]
[Requires<TypeScriptClientFeature>]
public sealed class NgAppClientFeature : ClientFeature, ITypeScriptFramework, IWebAppBuild
{
    readonly TypeScriptClientFeature _typeScript;

    /// <summary>
    /// Initializes a new feature.
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="model">The configuration model.</param>
    /// <param name="typeScript">The "TypeScript" feature of the client.</param>
    public NgAppClientFeature( PartyClient client, NgAppConfiguration model, TypeScriptClientFeature typeScript )
        : base( client )
    {
        Model = model;
        _typeScript = typeScript;
    }

    /// <summary>
    /// Gets the configuration model of the feature.
    /// </summary>
    public NgAppConfiguration Model { get; }

    /// <summary>
    /// Gets the path of the Angular project: the target project of the "TypeScript" feature of the client.
    /// </summary>
    public NormalizedPath ProjectPath => _typeScript.ProjectPath;

    /// <summary>
    /// Gets the output of the Angular application builder: "dist/{project folder}/browser".
    /// </summary>
    public NormalizedPath OutputPath => new NormalizedPath( "dist" ).AppendPart( ProjectPath.LastPart ).AppendPart( "browser" );

    /// <inheritdoc />
    public string RequestPath => Model.RequestPath ?? NgAppConfiguration.GetDefaultRequestPath( Client.Name );

    /// <inheritdoc />
    public int DevServerPort => Model.DevServerPort ?? 0;

    /// <summary>
    /// Gets "ng serve --port {port}" through the yarn of the project.
    /// </summary>
    /// <param name="yarnPath">The yarn release.</param>
    /// <param name="port">The port of the dev server.</param>
    /// <returns>The process to start.</returns>
    public ProcessStartInfo GetDevServerStart( string yarnPath, int port ) => new ProcessStartInfo( "node", $"\"{yarnPath}\" ng serve --port {port}" );
}

/// <summary>
/// The configuration model of the "NgApp" client feature: the web build of an Angular client. Its values are
/// <see cref="ConfigurationLevel.Compile"/>: the Angular engine writes them in the "angular.json" of the client, the run
/// time gets them from the generated code.
/// </summary>
[ConfigurationModel]
public sealed class NgAppConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the request path under which the party serves the client (the "baseHref" of the application):
    /// "/{kebab-name}" by default ("MiniApp" is served under "/mini-app"), "/" for the default client. It must start with
    /// a '/' and is unique among the clients of the App.
    /// </summary>
    [Compile]
    public string? RequestPath { get; init; }

    /// <summary>
    /// Gets the port of the dev server of the client: in Development, the host starts the dev server on this port
    /// (unless something already listens on it) and forwards to it. Required, unique in the App.
    /// </summary>
    [Compile]
    public int? DevServerPort { get; init; }

    /// <summary>
    /// Gets the default request path of a client: "/{kebab-name}".
    /// </summary>
    /// <param name="clientName">The client name.</param>
    /// <returns>The default request path.</returns>
    public static string GetDefaultRequestPath( string clientName ) => "/" + System.Text.Json.JsonNamingPolicy.KebabCaseLower.ConvertName( clientName );

    /// <inheritdoc />
    public void Validate( IConfigurationValidationContext context )
    {
        if( RequestPath != null && !RequestPath.StartsWith( '/' ) ) context.Error( $"'{context.Path}:RequestPath' is '{RequestPath}': it must start with a '/'." );
        if( DevServerPort is <= 0 or > 65535 ) context.Error( $"'{context.Path}:DevServerPort' is {DevServerPort}: a port is expected." );
    }
}

/// <summary>
/// Creates the "NgApp" feature of the clients that declare it. Its engine (<see cref="NgAppClientsAttribute"/>) makes
/// these clients client applications (their web build).
/// </summary>
[NgAppClients]
public sealed class NgAppClientFeatureDriver : ClientFeatureDriver<NgAppClientFeature, NgAppConfiguration>
{
    /// <inheritdoc />
    protected override NgAppClientFeature? Create( IActivityMonitor monitor, PartyClient client, NgAppConfiguration model )
    {
        // The requirements are checked: the "TypeScript" feature is here.
        var typeScript = client.GetFeature<TypeScriptClientFeature>();
        Throw.CheckState( typeScript != null );
        return new NgAppClientFeature( client, model, typeScript );
    }
}

/// <summary>
/// The engine of the "NgApp" client feature, on <see cref="NgAppClientFeatureDriver"/>: a TypeScript client that declares
/// "NgApp" is a client application, served by its host under its <see cref="NgAppConfiguration.RequestPath"/>.
/// </summary>
[System.AttributeUsage( System.AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
public sealed class NgAppClientsAttribute : EngineAttribute
{
    /// <summary>
    /// Initializes a new <see cref="NgAppClientsAttribute"/>.
    /// </summary>
    public NgAppClientsAttribute()
        : base( "CK.TS.Angular.Engine.NgAppClientsAttributeImpl, CK.TS.Angular.Engine" )
    {
    }
}
