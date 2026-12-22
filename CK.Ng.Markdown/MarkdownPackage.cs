using CK.TypeScript;
using CK.TS.Angular;

namespace CK.Ng.Markdown;

/// <summary>
/// Renders Markdown texts in an Angular application: imports the marked library and adds the standalone
/// <c>MarkdownComponent</c> (<c>&lt;ck-markdown [text]="..."&gt;</c>) to the generated code.
/// </summary>
[NgPackage]
// marked is made of ES modules in ".js" files ("type": "module", no CommonJS entry point): Jest must convert it.
[TypeScriptImportLibrary( "marked", "^18", DependencyKind.Dependency, EsmInJsFiles = true )]
[TypeScriptFile( "markdown.component.ts", "MarkdownComponent" )]
public class MarkdownPackage : TypeScriptPackage
{
}
