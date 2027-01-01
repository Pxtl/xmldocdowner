using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>safety</c>: a bold "Safety:" label plus the body.</summary>
    public sealed class SafetyRenderer : TagRendererBase {
        public static SafetyRenderer Instance { get; } = new();
        private SafetyRenderer() { }

        public override string Tag => "safety";
        public override bool IsBlock => true;
        protected override string FormatString => "**Safety**: {0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
