using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class TagRendererTests {
    static ConversionContext Context() {
        return new ConversionContext {
            AssemblyName = "TestAssembly",
            UnexpectedTagAction = UnexpectedTagActionEnum.Accept,
            WarningLogger = new TestWarningLogger()
        };
    }

    static string Md(string xml) {
        return xml.ToMarkDown(Context());
    }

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

    [Fact]
    public void Doc_Generics_RenderCSharpForm() {
        var xml = """
            <doc>
              <assembly><name>Example.Core</name></assembly>
              <members>
                <member name="T:Example.Core.MessageBus.MessageEnvelope`1">
                  <typeparam name="T">The type of the payload carried by this message envelope.</typeparam>
                  <summary>An immutable envelope that wraps a payload of type <typeparamref name="T"/>.</summary>
                </member>
                <member name="M:Example.Core.MessageBus.MessageEnvelope`1.#ctor(`0)">
                  <summary>Initializes a new instance of the <see cref="T:Example.Core.MessageBus.MessageEnvelope`1"/> class.</summary>
                  <param name="payload">The payload to wrap.</param>
                </member>
                <member name="P:Example.Core.MessageBus.MessageEnvelope`1.AttemptsCount">
                  <summary>The number of delivery attempts recorded so far.</summary>
                </member>
                <member name="M:Example.Core.Util.First``1(``0)">
                  <typeparam name="K">The type of the value.</typeparam>
                  <summary>Returns the first value, see <see cref="M:Example.Core.Util.Last``1(``0)"/>.</summary>
                  <param name="value">A value of type <typeparamref name="K"/>.</param>
                </member>
                <member name="M:Example.Core.Util.Last``1(``0)">
                  <typeparam name="K">The type of the value.</typeparam>
                  <summary>Returns the last value.</summary>
                </member>
              </members>
            </doc>
            """;
        var result = Md(xml);
        Assert.Contains("## Type MessageBus.MessageEnvelope<T>", result);
        Assert.Contains("#### Method MessageBus.MessageEnvelope<T>.#ctor(T)", result);
        Assert.Contains("#### Property MessageBus.MessageEnvelope<T>.AttemptsCount", result);
        Assert.Contains("#### Method Util.First<K>(K)", result);
        Assert.Contains("|T: |The type of the payload carried by this message envelope.|", result);
        Assert.Contains("|K: |The type of the value.|", result);
        Assert.Contains("[MessageEnvelope<T>](#type-messagebusmessageenvelopet)", result);
        Assert.Contains("[Last<K>(K)](#method-utillastkk)", result);
        Assert.DoesNotContain("`", result);
    }

    [Fact]
    public void Doc_GenericMethod_MixedTypeParamRefs() {
        var xml = """
            <doc>
              <assembly><name>Example.Core</name></assembly>
              <members>
                <member name="T:Example.Core.Box`2">
                  <typeparam name="K">The key type.</typeparam>
                  <typeparam name="V">The value type.</typeparam>
                  <summary>A pair.</summary>
                </member>
                <member name="M:Example.Core.Box`2.FetchBoth``1(``0,`0)">
                  <typeparam name="V2">The new value type.</typeparam>
                  <summary>Fetches both.</summary>
                </member>
              </members>
            </doc>
            """;
        var result = Md(xml);
        Assert.Contains("## Type Box<K, V>", result);
        Assert.Contains("#### Method Box<K, V>.FetchBoth<V2>(V2,K)", result);
    }

    [Fact]
    public void Doc_RendersAssemblyHeading() {
        var xml = "<doc><assembly><name>MyAsm</name></assembly><members><member name='T:MyAsm.Foo'><summary>Foo docs.</summary></member></members></doc>";
        var result = Md(xml);
        Assert.StartsWith("# MyAsm #", result);
        Assert.Contains("## Type Foo", result);
    }

    [Fact]
    public void Summary_RendersTextWithWhitespaceCollapsed() {
        var result = Md("<summary>Line one.\n\tLine two.</summary>");
        Assert.Contains("Line one. Line two.", result);
    }

    [Fact]
    public void Summary_RendersNestedInlineCodeText() {
        var result = Md("<summary>A <c>code</c> statement.</summary>");
        Assert.Contains("A `code` statement.", result);
    }

    [Fact]
    public void Summary_UnsupportedInlineTag_AcceptDropsText() {
        // <b> is not a recognized XML-doc tag; under Accept it renders empty but is treated
        // as inline, so the surrounding single spaces survive (master behavior: "A  statement.").
        var result = Md("<summary>A <b>bold</b> statement.</summary>");
        Assert.Contains("A  statement.", result);
    }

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
    public void Returns_RendersBoldLabel() {
        var result = Md("<returns>The result value.</returns>");
        Assert.Contains("**Returns**: The result value.", result);
    }

    [Fact]
    public void Example_RendersExampleHeading() {
        var result = Md("<example>var x = Do();</example>");
        Assert.Contains("##### Example: var x = Do();", result);
    }

    [Fact]
    public void Code_RendersFencedBlock() {
        var result = Md("<code lang='cs'>int x = 42;</code>");
        Assert.Contains("###### cs code", result);
        Assert.Contains("```", result);
        Assert.Contains("int x = 42;", result);
    }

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

    [Fact]
    public void Exception_RendersCrefLink() {
        var result = Md("<exception cref='T:System.InvalidOperationException'>Thrown when invalid.</exception>");
        Assert.Contains("[InvalidOperationException](#type-invalidoperationexception): Thrown when invalid.", result);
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

    [Fact]
    public void Remarks_RendersBlockquote() {
        var result = Md("<remarks>Extra note.</remarks>");
        Assert.Contains(">Extra note.", result);
    }

    [Fact]
    public void Value_RendersBoldLabel() {
        var result = Md("<value>The property value.</value>");
        Assert.Contains("**Value**: The property value.", result);
    }

    [Fact]
    public void None_RendersEmpty() {
        Assert.Equal("", Md("<none>anything</none>"));
    }

    [Fact]
    public void Summary_TrimsLeadingAndTrailingWhitespace() {
        var result = Md("<summary>\n    Indented text.\n</summary>");
        Assert.StartsWith("Indented text.\n\n", result);
    }

    [Fact]
    public void Text_CollapsesWhitespaceAtElementBoundaries() {
        var result = Md("<summary>A <c>c</c> B</summary>");
        Assert.Contains("A `c` B", result);
    }

    [Fact]
    public void Text_KeepsSingleSpaceBetweenInlineElements() {
        var result = Md("<summary><c>a</c> <c>b</c></summary>");
        Assert.StartsWith("`a` `b`\n\n", result);
    }

    [Fact]
    public void Text_DropsWhitespaceOnlyContentAtBlockEdge() {
        var result = Md("<summary>  \n  <c>x</c>  </summary>");
        Assert.StartsWith("`x`\n\n", result);
    }

    [Fact]
    public void Para_TrailingNewlinesCollapseToSingleBlankLine() {
        //para's trailing \n\n + summary's trailing \n\n would be four newlines
        //without RemoveRedundantLineBreaks (a format-string artifact XML-level
        //collapsing cannot see).
        var result = Md("<summary>First<para>Second</para></summary>");
        Assert.Equal("FirstSecond\n\n", result);
    }

    [Fact]
    public void CodeBlock_PreservesInteriorWhitespace() {
        var result = Md("<code lang='cs'>  int x = 1;\n  int y = 2;\n</code>");
        Assert.Contains("  int x = 1;", result);
    }

    [Fact]
    public void Br_RendersLineBreak() {
        //Markdown hard break: two trailing spaces + newline.
        var result = Md("<summary>First line<br/>Second line</summary>");
        Assert.Contains("First line  \nSecond line", result);
    }

    [Fact]
    public void SeeAlso_RendersHeadingWithCref() {
        var result = Md("<seealso cref='T:TestAssembly.Foo'/>");
        Assert.Contains("##### See also: T:TestAssembly.Foo", result);
    }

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

    [Fact]
    public void Safety_RendersBoldLabelParagraph() {
        var result = Md("<safety>Never dereference a null pointer.</safety>");
        Assert.Equal("**Safety**: Never dereference a null pointer.\n\n", result);
    }

    [Fact]
    public void Safety_WithPara_RendersLabelThenParagraphs() {
        var result = Md("<safety><para>First.</para><para>Second.</para></safety>");
        Assert.Equal("**Safety**: First.\n\nSecond.\n\n", result);
    }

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
