using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ExceptionRendererTests : TagRendererTestBase {
    [Fact]
    public void Exception_RendersCrefLink() {
        var result = Md("<exception cref='T:System.InvalidOperationException'>Thrown when invalid.</exception>");
        Assert.Contains("[InvalidOperationException](#type-invalidoperationexception): Thrown when invalid.", result);
    }
}
