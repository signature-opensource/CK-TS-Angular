using CK.Core;
using CK.Engine.ReaDI;
using CK.Setup;
using CK.TypeCache;
using System;

namespace CK.TS.Angular.Engine;

/// <summary>
/// The engine of the "NgApp" client feature (<see cref="NgAppClientFeatureDriver"/>): a TypeScript client that declares
/// it is a client application. Its web build is the model of the feature (<see cref="NgAppConfiguration"/>): its request
/// path ("/{kebab-name}" by default) and its DevServerPort.
/// </summary>
[ReaDI]
public sealed class NgAppClientsAttributeImpl : EngineAttributeImpl<ICachedType, NgAppClientsAttribute>
{
    /// <summary>
    /// Makes the TypeScript clients that declare "NgApp" client applications.
    /// </summary>
    /// <param name="monitor">The monitor.</param>
    /// <param name="app">The App.</param>
    /// <param name="targets">The TypeScript clients of the App.</param>
    [ReaDI]
    public void CompleteTargets( IActivityMonitor monitor, AppGenContext app, TypeScriptTargets targets )
    {
        foreach( var target in targets.Targets )
        {
            var s = target.ClientSection.TryGetSection( NgAppAppBuilderContributor.NgAppFeatureName );
            // A feature turned off ("NgApp": false) is not there.
            if( s == null || string.Equals( s.Value, "false", StringComparison.OrdinalIgnoreCase ) ) continue;
            NgAppConfiguration? m = null;
            // A bare true has no section: the defaults of the model.
            if( s.Value == null )
            {
                var collector = new UserMessageCollector( new CurrentCultureInfo( new TranslationService(), NormalizedCultureInfo.CodeDefault ) );
                ConfigurationModelReader.TryRead( s, s.Path, collector, out m );
                collector.DumpLogs( monitor );
                if( m == null ) continue;
            }
            m ??= new NgAppConfiguration();
            targets.SetClientApplication( target, m.RequestPath ?? NgAppConfiguration.GetDefaultRequestPath( target.Name ), m.DevServerPort );
        }
    }
}
