using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class SafetyRendererTests : TagRendererTestBase {
    [Fact]
    public void Safety_RendersBoldLabelParagraph() {
        var result = Md("<safety>Never dereference a null pointer.</safety>");
        Assert.Equal("**Safety**: Never dereference a null pointer.\n\n", result);
    }

    [Fact]
    public void Safety_WithPara_RendersLabelThenParagraphs() {
        var result = Md("<safety><para>First.</para><para>Second.</para></safety>");
        Assert.Equal("**Safety**: First.\n\nSecond.\n\n", result);
    }
}
