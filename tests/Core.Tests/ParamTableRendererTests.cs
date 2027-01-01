using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ParamTableRendererTests : TagRendererTestBase {
    [Fact]
    public void Param_RendersFirstParamTable() {
        var result = Md("<member name='M:TestAssembly.Foo.Bar(int)'><param name='zeta42'>The zeta value.</param></member>");
        Assert.Contains("|Name | Description |", result);
        Assert.Contains("|zeta42: |The zeta value.|", result);
    }

    [Fact]
    public void ParamRef_RendersInlineCode() {
        var result = Md("<summary>See <paramref name='x'/> for more.</summary>");
        Assert.Contains("`x`", result);
    }

    [Fact]
    public void TypeParam_RendersTableRow() {
        var result = Md("<typeparam name='T'>The type parameter.</typeparam>");
        Assert.Contains("|T: |The type parameter.|", result);
    }

    [Fact]
    public void MultipleTypeParams_ShareSingleTable() {
        var xml = "<member name='M:TestAssembly.Foo.Bar(T,U)'><typeparam name='T'>The first type.</typeparam>\n  <typeparam name='U'>The second type.</typeparam></member>";
        var result = Md(xml);
        Assert.Equal(
            "#### Method Foo.Bar(T,U)\n\n"
            + "|Name | Description |\n|-----|------|\n|T: |The first type.|\n|U: |The second type.|\n\n---\n",
            result);
    }

    [Fact]
    public void TypeParamsThenParams_RenderTwoTablesSeparatedByBlankLine() {
        //issue #18: the param table must not be glued to the typeparam table.
        var xml = "<member name='M:TestAssembly.Foo.Bar(T)'><typeparam name='T'>The type.</typeparam>\n  <param name='x'>The x param.</param></member>";
        var result = Md(xml);
        Assert.Equal(
            "#### Method Foo.Bar(T)\n\n"
            + "|Name | Description |\n|-----|------|\n|T: |The type.|\n"
            + "\n"
            + "|Name | Description |\n|-----|------|\n|x: |The x param.|\n\n---\n",
            result);
    }
}
