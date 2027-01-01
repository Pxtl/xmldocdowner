using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class BrRendererTests : TagRendererTestBase {
    [Fact]
    public void Br_RendersLineBreak() {
        //Markdown hard break: two trailing spaces + newline.
        var result = Md("<summary>First line<br/>Second line</summary>");
        Assert.Contains("First line  \nSecond line", result);
    }
}
