using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ReturnsRendererTests : TagRendererTestBase {
    [Fact]
    public void Returns_RendersBoldLabel() {
        var result = Md("<returns>The result value.</returns>");
        Assert.Contains("**Returns**: The result value.", result);
    }
}
