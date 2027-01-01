using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class WhitespaceTests : TagRendererTestBase {
    [Fact]
    public void Text_CollapsesWhitespaceAtElementBoundaries() {
        var result = Md("<summary>A <c>c</c> B</summary>");
        Assert.Contains("A `c` B", result);
    }

    [Fact]
    public void Text_KeepsSingleSpaceBetweenInlineElements() {
        var result = Md("<summary><c>a</c> <c>b</c></summary>");
        Assert.StartsWith("`a` `b`\n\n", result);
    }

    [Fact]
    public void Text_DropsWhitespaceOnlyContentAtBlockEdge() {
        var result = Md("<summary>  \n  <c>x</c>  </summary>");
        Assert.StartsWith("`x`\n\n", result);
    }

    [Fact]
    public void Para_TrailingNewlinesCollapseToSingleBlankLine() {
        //para's trailing \n\n + summary's trailing \n\n would be four newlines
        //without RemoveRedundantLineBreaks (a format-string artifact XML-level
        //collapsing cannot see).
        var result = Md("<summary>First<para>Second</para></summary>");
        Assert.Equal("FirstSecond\n\n", result);
    }
}
