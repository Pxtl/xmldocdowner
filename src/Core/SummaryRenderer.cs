using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>summary</c>: the body text followed by a blank line.</summary>
    public sealed class SummaryRenderer : TagRendererBase {
        public static SummaryRenderer Instance { get; } = new();
        private SummaryRenderer() { }

        public override string Tag => "summary";
        public override bool IsBlock => true;
        protected override string FormatString => "{0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
