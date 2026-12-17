using CK.Core;
using CK.Setup;
using CK.TypeScript.Engine;
using System;

namespace CK.TS.Angular.Engine;

/// <summary>
/// Implements <see cref="NgLocalesAttribute"/>.
/// </summary>
[ReaDI]
public sealed class NgLocalesAttributeImpl : TypeScriptGroupOrPackageAttributeImplExtension<NgLocalesAttribute>
{
    /// <inheritdoc/>
    protected override bool OnResPackageAvailable( IActivityMonitor monitor,
                                                   TypeScriptContext context,
                                                   TypeScriptGroupOrPackageAttributeImpl tsPackage,
                                                   ResSpaceData spaceData,
                                                   ResPackage package )
    {
        context.GetAngularCodeGen().Locales.AddFeature( package.Index, Attribute, Type.ToCSharpName() );
        return true;
    }
}
