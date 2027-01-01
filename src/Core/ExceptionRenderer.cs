using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>exception</c> as a cref link plus the description.</summary>
    public sealed class ExceptionRenderer : TagRendererBase {
        public static ExceptionRenderer Instance { get; } = new();
        private ExceptionRenderer() { }

        public override string Tag => "exception";
        public override bool IsBlock => true;
        protected override string FormatString => "[{0}](#{1}): {2}\n\n";

        protected override IEnumerable<string> Extract(XElement el, ConversionContext context) {
            var cref = el.Attribute("cref")?.Value ?? "";
            return new[] { XmlToMarkdown.LastDotSegment(XmlToMarkdown.ExpandGenericNames(cref, null, context)), XmlToMarkdown.MemberCrefAnchor(cref, context), el.Nodes().ToMarkDown(context).Trim() };
        }
    }
}
