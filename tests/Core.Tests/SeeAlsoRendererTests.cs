using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class SeeAlsoRendererTests : TagRendererTestBase {
    [Fact]
    public void SeeAlso_RendersHeadingWithCref() {
        var result = Md("<seealso cref='T:TestAssembly.Foo'/>");
        Assert.Contains("##### See also: T:TestAssembly.Foo", result);
    }
}
