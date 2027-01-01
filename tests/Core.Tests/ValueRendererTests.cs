using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ValueRendererTests : TagRendererTestBase {
    [Fact]
    public void Value_RendersBoldLabel() {
        var result = Md("<value>The property value.</value>");
        Assert.Contains("**Value**: The property value.", result);
    }
}
