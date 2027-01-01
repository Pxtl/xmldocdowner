using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>value</c>: a bold "Value:" label plus the body.</summary>
    public sealed class ValueRenderer : TagRendererBase {
        public static ValueRenderer Instance { get; } = new();
        private ValueRenderer() { }

        public override string Tag => "value";
        public override bool IsBlock => true;
        protected override string FormatString => "**Value**: {0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
