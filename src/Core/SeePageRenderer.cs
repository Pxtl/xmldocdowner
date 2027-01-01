using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders <c>see</c> (fan-out, non-anchor): a link to the referenced member's heading.
    /// </summary>
    public sealed class SeePageRenderer : TagRendererBase {
        public static SeePageRenderer Instance { get; } = new();
        private SeePageRenderer() { }

        public override string Tag => "seePage";
        protected override string FormatString => "[{0}](#{1})";

        protected override IEnumerable<string> Extract(XElement el, ConversionContext context) {
            var cref = el.Attribute("cref")?.Value ?? "";
            var label = el.Nodes().ToMarkDown(context).Trim();
            return new[] { label.Length > 0 ? label : XmlToMarkdown.LastDotSegment(XmlToMarkdown.ExpandGenericNames(cref, null, context)), XmlToMarkdown.MemberCrefAnchor(cref, context) };
        }
    }
}
