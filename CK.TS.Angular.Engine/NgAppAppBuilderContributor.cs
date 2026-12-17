using CK.Core;
using CK.Setup;
using System;
using System.Collections.Generic;
using System.Linq;

[assembly: AppBuilderContributor( typeof( CK.TS.Angular.Engine.NgAppAppBuilderContributor ) )]

namespace CK.TS.Angular.Engine;

/// <summary>
/// Checks the clients that declare the "NgApp" client feature (<see cref="NgAppClientFeature"/>): the Compile view of its
/// model (<see cref="NgAppConfiguration"/>) is their web build, that the engine (<see cref="NgAppClientsAttributeImpl"/>)
/// reads to make them client applications.
/// <list type="bullet">
///   <item>"NgApp" requires "TypeScript": a client that declares "NgApp" without "TypeScript" is an error.</item>
///   <item>The request paths are unique among the clients of an App.</item>
/// </list>
/// </summary>
public sealed class NgAppAppBuilderContributor : IAppBuilderContributor
{
    /// <summary>
    /// The name of the client feature: "NgApp".
    /// </summary>
    public const string NgAppFeatureName = "NgApp";

    readonly PartyClientAppBuilderContributor _clients;

    /// <summary>
    /// Initializes a new contributor.
    /// </summary>
    /// <param name="clients">The declared clients of the parties.</param>
    public NgAppAppBuilderContributor( PartyClientAppBuilderContributor clients )
    {
        _clients = clients;
    }

    /// <inheritdoc />
    public bool Contribute( IActivityMonitor monitor, AppBuilderContext context )
    {
        bool success = true;
        // A feature turned off ("NgApp": false) is not there.
        foreach( var app in _clients.Clients.Where( c => c.Features.TryGetValue( NgAppFeatureName, out var f ) && !string.Equals( f.Value, "false", StringComparison.OrdinalIgnoreCase ) )
                                                .GroupBy( c => c.App ) )
        {
            var requestPaths = new Dictionary<string, string>( StringComparer.OrdinalIgnoreCase );
            foreach( var c in app )
            {
                if( !TypeScriptAppBuilderContributor.HasTypeScript( c ) )
                {
                    monitor.Error( $"The {c} declares \"{NgAppFeatureName}\" that requires \"{TypeScriptAppBuilderContributor.FeatureName}\": add \"{TypeScriptAppBuilderContributor.FeatureName}\": true (or its section) to the client." );
                    success = false;
                    continue;
                }
                // A bare true has no section: the defaults of the model.
                var m = c.GetCompileView<NgAppConfiguration>( NgAppFeatureName ) ?? new NgAppConfiguration();
                // The Compile view is not validated (its other values are their defaults): its values are checked here.
                if( m.RequestPath != null && !m.RequestPath.StartsWith( '/' ) )
                {
                    monitor.Error( $"The request path '{m.RequestPath}' of the {c} must start with a '/'." );
                    success = false;
                    continue;
                }
                if( m.DevServerPort is <= 0 or > 65535 )
                {
                    monitor.Error( $"The DevServerPort {m.DevServerPort} of the {c} is not a port." );
                    success = false;
                    continue;
                }
                var requestPath = m.RequestPath ?? NgAppConfiguration.GetDefaultRequestPath( c.Name );
                if( !requestPaths.TryAdd( requestPath, c.Name ) )
                {
                    monitor.Error( $"The clients '{requestPaths[requestPath]}' and '{c.Name}' of {c.App} have the same request path '{requestPath}'." );
                    success = false;
                }
            }
        }
        return success;
    }

    /// <inheritdoc />
    public bool OnContributed( IActivityMonitor monitor, AppBuilderContext context ) => true;
}
