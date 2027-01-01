using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>param</c> as a two-column table row.</summary>
    public sealed class ParamRenderer : TagRendererBase {
        public static ParamRenderer Instance { get; } = new();
        private ParamRenderer() { }

        public override string Tag => "param";
        public override bool IsBlock => true;
        protected override string FormatString => "|{0}: |{1}|\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBody("name", el, context);
    }
}
