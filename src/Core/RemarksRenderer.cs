using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>remarks</c> as a blockquote.</summary>
    public sealed class RemarksRenderer : TagRendererBase {
        public static RemarksRenderer Instance { get; } = new();
        private RemarksRenderer() { }

        public override string Tag => "remarks";
        public override bool IsBlock => true;
        protected override string FormatString => "\n\n>{0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
