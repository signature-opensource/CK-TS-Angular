using CK.Core;
using CK.Setup;
using CK.TypeScript.Engine;
using System;

namespace CK.TS.Angular.Engine;

/// <summary>
/// Implements <see cref="NgLocalesImportAttribute"/>.
/// </summary>
[ReaDI]
public sealed class NgLocalesImportAttributeImpl : TypeScriptGroupOrPackageAttributeImplExtension<NgLocalesImportAttribute>
{
    /// <inheritdoc/>
    protected override bool OnResPackageAvailable( IActivityMonitor monitor,
                                                   TypeScriptContext context,
                                                   TypeScriptGroupOrPackageAttributeImpl tsPackage,
                                                   ResSpaceData spaceData,
                                                   ResPackage package )
    {
        context.GetAngularCodeGen().Locales.AddImport( package.Index, Attribute.SymbolNames, Attribute.From );
        return true;
    }
}
