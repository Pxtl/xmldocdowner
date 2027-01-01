using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>typeparam</c> as a two-column table row.</summary>
    public sealed class TypeParamRenderer : TagRendererBase {
        public static TypeParamRenderer Instance { get; } = new();
        private TypeParamRenderer() { }

        public override string Tag => "typeparam";
        public override bool IsBlock => true;
        protected override string FormatString => "|{0}: |{1}|\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBody("name", el, context);
    }
}
