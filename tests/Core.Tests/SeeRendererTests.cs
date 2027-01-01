using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class SeeRendererTests : TagRendererTestBase {
    [Fact]
    public void See_RendersPageLink() {
        var result = Md("<see cref='T:TestAssembly.Foo'>Click here</see>");
        Assert.Contains("[Click here](#type-foo)", result);
    }

    [Fact]
    public void See_SelfClosing_UsesCrefNameAsLinkText() {
        var result = Md("<see cref='T:TestAssembly.Foo'/>");
        Assert.Contains("[Foo](#type-foo)", result);
    }

    [Fact]
    public void See_MethodCref_UsesMethodHeadingAnchor() {
        var result = Md("<see cref='M:TestAssembly.Foo.Bar(System.String)'>call it</see>");
        Assert.Contains("[call it](#method-foobarsystemstring)", result);
    }

    [Fact]
    public void See_CrossAssembly_StripsTargetNamespace() {
        var result = Md("<see cref='T:OtherAssembly.Baz'/>");
        Assert.Contains("[Baz](#type-baz)", result);
    }

    [Fact]
    public void See_GenericCref_KeepsBackticksInLinkText() {
        var result = Md("<see cref='T:TestAssembly.Foo`1'/>");
        Assert.Contains("[Foo`1](#type-foo1)", result);
    }

    [Fact]
    public void See_RendersAnchorLink() {
        var result = Md("<see cref='!:#top'>To the top</see>");
        Assert.Contains("[To the top](#top)", result);
    }

    [Fact]
    public void SeeAnchor_SelfClosing_UsesAnchorAsLinkText() {
        var result = Md("<see cref='!:#top'/>");
        Assert.Contains("[top](#top)", result);
    }
}
