using CK.Core;

namespace CK.TS.Angular;

/// <summary>
/// Root type that triggers the Angular engine: a TypeScript client that has it in its type set is an Angular application.
/// </summary>
[AngularCodeGenerator]
public static class CKGenAppModule
{
}

/// <summary>
/// The engine of the Angular code generation, on <see cref="CKGenAppModule"/>: it adds the Angular code generator to the
/// TypeScript clients that have it in their type set.
/// </summary>
[System.AttributeUsage( System.AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
public sealed class AngularCodeGeneratorAttribute : EngineAttribute
{
    /// <summary>
    /// Initializes a new <see cref="AngularCodeGeneratorAttribute"/>.
    /// </summary>
    public AngularCodeGeneratorAttribute()
        : base( "CK.TS.Angular.Engine.AngularCodeGeneratorImpl, CK.TS.Angular.Engine" )
    {
    }
}
