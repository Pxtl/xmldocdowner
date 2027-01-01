using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class CodeRendererTests : TagRendererTestBase {
    [Fact]
    public void Code_RendersFencedBlock() {
        var result = Md("<code lang='cs'>int x = 42;</code>");
        Assert.Contains("###### cs code", result);
        Assert.Contains("```", result);
        Assert.Contains("int x = 42;", result);
    }

    [Fact]
    public void CodeBlock_PreservesInteriorWhitespace() {
        var result = Md("<code lang='cs'>  int x = 1;\n  int y = 2;\n</code>");
        Assert.Contains("  int x = 1;", result);
    }
}
