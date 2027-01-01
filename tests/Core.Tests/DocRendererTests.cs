using PxtlCa.XmlCommentMarkDownGenerator.Core.Tests.Util;
using Xunit;

namespace PxtlCa.XmlCommentMarkDownGenerator.Core.Tests;

public class DocRendererTests : TagRendererTestBase {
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
}
