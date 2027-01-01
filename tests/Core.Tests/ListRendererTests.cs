using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class ListRendererTests : TagRendererTestBase {
    [Fact]
    public void List_Bullet_RendersBulletList() {
        var xml = "<list type='bullet'><item>First item</item><item>Second item</item></list>";
        var result = Md(xml);
        Assert.Equal("- First item\n- Second item\n\n", result);
    }

    [Fact]
    public void List_Number_RendersNumberedList() {
        var xml = "<list type='number'><item>First</item><item>Second</item></list>";
        var result = Md(xml);
        Assert.Equal("1. First\n2. Second\n\n", result);
    }

    [Fact]
    public void List_Definition_RendersTwoColumnTable() {
        var xml = "<list type='definition'>"
            + "<listheader><term>Term</term><description>Description</description></listheader>"
            + "<item><term>Assembly</term><description>The library built from a compilation.</description></item>"
            + "<item><term>Namespace</term><description>A logical grouping of related types.</description></item>"
            + "</list>";
        var result = Md(xml);
        Assert.Equal(
            "| Term | Description |\n|-----|-----|\n"
            + "| Assembly | The library built from a compilation. |\n"
            + "| Namespace | A logical grouping of related types. |\n\n",
            result);
    }

    [Fact]
    public void List_Table_RendersTwoColumnTable() {
        var xml = "<list type='table'>"
            + "<listheader><term>Assembly</term><description>Description</description></listheader>"
            + "<item><term>Core</term><description>The core library.</description></item>"
            + "</list>";
        var result = Md(xml);
        Assert.Equal(
            "| Assembly | Description |\n|-----|-----|\n"
            + "| Core | The core library. |\n\n",
            result);
    }

    [Fact]
    public void List_Termdef_RendersTwoColumnTableLikeDefinition() {
        var xml = "<list type='termdef'>"
            + "<listheader><term>Term</term><description>Description</description></listheader>"
            + "<item><term>Foo</term><description>The foo.</description></item>"
            + "</list>";
        var result = Md(xml);
        Assert.Equal(
            "| Term | Description |\n|-----|-----|\n"
            + "| Foo | The foo. |\n\n",
            result);
    }

    [Fact]
    public void List_IsBlockElement_DropsAdjacentWhitespace() {
        var xml = "<remarks>Before. <list type='bullet'><item>One</item></list></remarks>";
        var result = Md(xml);
        Assert.Equal("\n\n>Before.- One\n\n", result);
    }
}
