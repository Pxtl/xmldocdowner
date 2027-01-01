using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class NoneRendererTests : TagRendererTestBase {
    [Fact]
    public void None_RendersEmpty() {
        Assert.Equal("", Md("<none>anything</none>"));
    }
}
