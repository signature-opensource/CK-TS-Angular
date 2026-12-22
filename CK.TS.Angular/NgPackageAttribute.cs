using CK.TypeScript;
using System.Runtime.CompilerServices;

namespace CK.TS.Angular;

/// <summary>
/// Decorates a <see cref="TypeScriptPackage"/> of Angular code that is not an Angular component (<see cref="NgComponentAttribute"/>):
/// it is in the Angular space (<see cref="INgAppSpaceKindAttribute"/>), so only an Angular client has it. It is a
/// <see cref="TypeScriptPackageAttribute"/> otherwise.
/// <para>
/// A TypeScript package that requires an Angular package is an Angular package: it must use this attribute (or another
/// Angular one), the engine checks it.
/// </para>
/// </summary>
public sealed class NgPackageAttribute : TypeScriptPackageAttribute, INgAppSpaceKindAttribute
{
    /// <summary>
    /// Initializes a new <see cref="NgPackageAttribute"/>.
    /// </summary>
    /// <param name="callerFilePath">Automatically set by the Roslyn compiler and used to compute the associated embedded resource folder.</param>
    public NgPackageAttribute( [CallerFilePath] string? callerFilePath = null )
        : base( "CK.TypeScript.Engine.TypeScriptGroupOrPackageAttributeImpl, CK.TypeScript.Engine", callerFilePath )
    {
    }
}
