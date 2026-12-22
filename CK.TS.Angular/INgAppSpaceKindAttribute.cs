using CK.TypeScript;

namespace CK.TS.Angular;

/// <summary>
/// The space kind of the Angular client feature (<see cref="NgAppClientFeature"/>): the types that an Angular client
/// chooses. It extends the TypeScript one (<see cref="ITypeScriptSpaceKindAttribute"/>): an Angular type is a TypeScript
/// type, a client needs both features to have it.
/// <para>
/// The Angular attributes implement it: <see cref="NgComponentAttribute"/> (and <see cref="NgRoutedComponentAttribute"/>),
/// <see cref="NgModuleAttribute"/>, <see cref="NgPackageAttribute"/> (an Angular package that is not a component), and the
/// attributes that extend a package with Angular code (<see cref="NgProviderAttribute"/>, <see cref="NgProviderImportAttribute"/>,
/// <see cref="NgLocalesAttribute"/>, <see cref="NgLocalesImportAttribute"/>).
/// </para>
/// </summary>
public interface INgAppSpaceKindAttribute : ITypeScriptSpaceKindAttribute
{
}
