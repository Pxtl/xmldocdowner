using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class SummaryRendererTests : TagRendererTestBase {
    [Fact]
    public void Summary_RendersTextWithWhitespaceCollapsed() {
        var result = Md("<summary>Line one.\n\tLine two.</summary>");
        Assert.Contains("Line one. Line two.", result);
    }

    [Fact]
    public void Summary_RendersNestedInlineCodeText() {
        var result = Md("<summary>A <c>code</c> statement.</summary>");
        Assert.Contains("A `code` statement.", result);
    }

    [Fact]
    public void Summary_UnsupportedInlineTag_AcceptDropsText() {
        // <b> is not a recognized XML-doc tag; under Accept it renders empty but is treated
        // as inline, so the surrounding single spaces survive (master behavior: "A  statement.").
        var result = Md("<summary>A <b>bold</b> statement.</summary>");
        Assert.Contains("A  statement.", result);
    }

    [Fact]
    public void Summary_TrimsLeadingAndTrailingWhitespace() {
        var result = Md("<summary>\n    Indented text.\n</summary>");
        Assert.StartsWith("Indented text.\n\n", result);
    }
}
