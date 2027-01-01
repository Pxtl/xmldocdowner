namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;

// Shared helpers for the per-renderer test classes (moved out of TagRendererTests).
// Test classes inherit this so their method bodies stay identical to the original
// TagRendererTests (which called the local `Md`).
public class TagRendererTestBase {
    protected ConversionContext Context() {
        return new ConversionContext {
            AssemblyName = "TestAssembly",
            UnexpectedTagAction = UnexpectedTagActionEnum.Accept,
            WarningLogger = new TestWarningLogger()
        };
    }

    protected string Md(string xml) {
        return xml.ToMarkDown(Context());
    }
}
