using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders <c>see</c> (fan-out, anchor: a cref starting with "!:#"): a link to a
    /// page anchor.
    /// </summary>
    public sealed class SeeAnchorRenderer : TagRendererBase {
        public static SeeAnchorRenderer Instance { get; } = new();
        private SeeAnchorRenderer() { }

        public override string Tag => "seeAnchor";
        protected override string FormatString => "[{0}](#{1})";

        protected override IEnumerable<string> Extract(XElement el, ConversionContext context) {
            var cref = el.Attribute("cref")?.Value ?? "";
            var anchor = cref.StartsWith("!:#") ? cref.Substring(3) : cref;
            var label = el.Nodes().ToMarkDown(context).Trim();
            return new[] { label.Length > 0 ? label : anchor, anchor.ToLowerInvariant() };
        }
    }
}
