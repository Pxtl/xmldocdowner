using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class MemberTests : TagRendererTestBase {
    [Fact]
    public void Member_T_RendersTypeHeading() {
        var result = Md("<member name='T:TestAssembly.Foo'><summary>Foo docs.</summary></member>");
        Assert.Contains("## Type Foo", result);
    }

    [Theory]
    [InlineData("M:", "#### Method")]
    [InlineData("F:", "#### Field")]
    [InlineData("P:", "#### Property")]
    [InlineData("E:", "#### Event")]
    public void Member_Prefixes_RenderHeadings(string prefix, string heading) {
        var result = Md($"<member name='{prefix}TestAssembly.Foo.Bar'><summary>Bar docs.</summary></member>");
        Assert.Contains(heading, result);
    }

    [Fact]
    public void Member_NameStripsAssemblyNamespace() {
        var result = Md("<member name='M:TestAssembly.Foo.Bar(int)'><summary>Bar docs.</summary></member>");
        Assert.Contains("Method Foo.Bar(int)", result);
    }

    [Fact]
    public void Member_GenericType_ExpandsAryFromTypeParams() {
        var xml = "<member name='T:TestAssembly.MsgBus.MessageEnvelope`1'><typeparam name='T'>The payload type.</typeparam><summary>Envelope docs.</summary></member>";
        var result = Md(xml);
        Assert.Contains("## Type MsgBus.MessageEnvelope<T>", result);
        Assert.Contains("|T: |The payload type.|", result);
    }

    [Fact]
    public void Member_GenericType_TwoParams_ExpandBoth() {
        var xml = "<member name='T:TestAssembly.Pair`2'><typeparam name='T'>The first.</typeparam><typeparam name='U'>The second.</typeparam><summary>A pair.</summary></member>";
        var result = Md(xml);
        Assert.Contains("## Type Pair<T, U>", result);
    }

    [Fact]
    public void Member_GenericType_UnknownAryStaysClrForm() {
        var result = Md("<member name='T:TestAssembly.Mystery`2'><summary>Mystery.</summary></member>");
        Assert.Contains("## Type Mystery`2", result);
    }
}
