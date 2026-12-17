using CK.Core;
using CK.Setup;
using CK.TypeScript.Engine;
using System;

namespace CK.TS.Angular.Engine;

/// <summary>
/// Implements <see cref="NgProviderAttribute"/>.
/// </summary>
[ReaDI]
public partial class NgProviderAttributeImpl : TypeScriptGroupOrPackageAttributeImplExtension<NgProviderAttribute>
{
    /// <inheritdoc/>
    protected override bool OnResPackageAvailable( IActivityMonitor monitor,
                                                   TypeScriptContext context,
                                                   TypeScriptGroupOrPackageAttributeImpl tsPackage,
                                                   ResSpaceData spaceData,
                                                   ResPackage package )
    {
        var angular = context.GetAngularCodeGen();
        var source = Type.ToCSharpName() + Attribute.SourceNameSuffix;
        angular.AddNgProvider( Attribute.ProviderCode, source );
        return true;
    }
}
