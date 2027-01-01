using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class CompletionListRendererTests : TagRendererTestBase {
    [Fact]
    public void CompletionList_TypeCref_RendersBulletListWithLink() {
        var result = Md("<completionlist cref='T:TestAssembly.Foo'/>");
        Assert.Equal("##### Completion list\n\n- [Foo](#type-foo)\n\n", result);
    }

    [Fact]
    public void CompletionList_MethodCref_RendersBulletListWithLink() {
        var result = Md("<completionlist cref='M:TestAssembly.Foo.Bar(int)'/>");
        Assert.Equal("##### Completion list\n\n- [Bar(int)](#method-foobarint)\n\n", result);
    }

    [Fact]
    public void CompletionList_IsBlockElement_DropsAdjacentWhitespace() {
        var result = Md("<remarks>Before. <completionlist cref='T:TestAssembly.Foo'/></remarks>");
        Assert.Equal("\n\n>Before.##### Completion list\n\n- [Foo](#type-foo)\n\n", result);
    }
}
