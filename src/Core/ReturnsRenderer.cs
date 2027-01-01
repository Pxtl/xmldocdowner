using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>returns</c>: a bold "Returns:" label plus the body.</summary>
    public sealed class ReturnsRenderer : TagRendererBase {
        public static ReturnsRenderer Instance { get; } = new();
        private ReturnsRenderer() { }

        public override string Tag => "returns";
        public override bool IsBlock => true;
        protected override string FormatString => "**Returns**: {0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
