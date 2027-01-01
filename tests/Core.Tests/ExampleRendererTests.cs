using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ExampleRendererTests : TagRendererTestBase {
    [Fact]
    public void Example_RendersExampleHeading() {
        var result = Md("<example>var x = Do();</example>");
        Assert.Contains("##### Example: var x = Do();", result);
    }
}
