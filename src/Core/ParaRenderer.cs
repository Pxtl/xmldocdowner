using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>para</c>: the body text followed by a blank line.</summary>
    public sealed class ParaRenderer : TagRendererBase {
        public static ParaRenderer Instance { get; } = new();
        private ParaRenderer() { }

        public override string Tag => "para";
        public override bool IsBlock => true;
        protected override string FormatString => "{0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
