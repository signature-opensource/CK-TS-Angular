using CK.Core;
using CK.Setup;
using CK.TypeScript;
using CK.TypeScript.Engine;
using CK.TypeScript.CodeGen;
using System;
using CK.EmbeddedResources;

namespace CK.TS.Angular.Engine;

/// <summary>
/// Implements <see cref="NgModuleAttribute"/>.
/// </summary>
[ReaDI]
public class NgModuleAttributeImpl : TypeScriptGroupOrPackageAttributeImpl
{
    string _kebabName = string.Empty;

    /// <summary>
    /// Checks the decorated type (a sealed NgModule whose name ends with "Module") and appends the kebab name of
    /// the module to the <see cref="TypeScriptGroupOrPackageAttributeImpl.TypeScriptFolder"/>.
    /// </summary>
    /// <param name="monitor">The monitor to use.</param>
    /// <returns>True on success, false on error.</returns>
    protected override bool OnInitialized( IActivityMonitor monitor )
    {
        bool success = base.OnInitialized( monitor );
        var type = DecoratedType;
        if( !typeof( NgModule ).IsAssignableFrom( type ) )
        {
            monitor.Error( $"[NgModule] can only decorate a NgModule: '{type:N}' is not a NgModule." );
            success = false;
        }
        success &= NgComponentAttributeImpl.CheckComponentName( monitor, type, "Module", out _kebabName, out _ );
        SetTypeScriptFolder( TypeScriptFolder.AppendPart( _kebabName ) );
        return success;
    }

    /// <summary>
    /// Gets the module name that is the C# <see cref="TypeScriptGroupOrPackageAttributeImpl.DecoratedType"/> name (with "Module" suffix).
    /// </summary>
    public string ModuleName => DecoratedType.Name;

    /// <summary>
    /// Overridden to handle the component "*.module.ts" file name.
    /// </summary>
    /// <param name="monitor">The monitor to use.</param>
    /// <param name="context">The context.</param>
    /// <param name="spaceBuilder">The resource space builder.</param>
    /// <param name="d">The package descriptor for this package.</param>
    /// <returns>True on success, false on error.</returns>
    protected override bool OnCreateResPackageDescriptor( IActivityMonitor monitor,
                                                          TypeScriptContext context,
                                                          ResSpaceConfiguration spaceBuilder,
                                                          ResPackageDescriptor d )
    {
        var fName = _kebabName + ".module.ts";
        if( !d.Resources.TryGetExpectedResource( monitor, fName, out var res ) )
        {
            return false;
        }
        var file = context.Root.Root.FindOrCreateResourceFile( res, TypeScriptFolder.AppendPart( fName ) );
        ITSDeclaredFileType tsType = file.DeclareType( ModuleName );

        return base.OnCreateResPackageDescriptor( monitor, context, spaceBuilder, d )
               && context.GetAngularCodeGen().RegisterModule( monitor, this, tsType );
    }

}
