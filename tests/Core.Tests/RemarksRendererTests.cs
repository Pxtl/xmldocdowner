using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class RemarksRendererTests : TagRendererTestBase {
    [Fact]
    public void Remarks_RendersBlockquote() {
        var result = Md("<remarks>Extra note.</remarks>");
        Assert.Contains(">Extra note.", result);
    }
}
