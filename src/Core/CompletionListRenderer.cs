using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders <c>completionlist</c>. The XML carries no list: the completions are generated
    /// client-side from the referenced member, so the markdown lists the referenced member as
    /// a link, like see/exception.
    /// </summary>
    public sealed class CompletionListRenderer : TagRendererBase {
        public static CompletionListRenderer Instance { get; } = new();
        private CompletionListRenderer() { }

        public override string Tag => "completionlist";
        public override bool IsBlock => true;
        protected override string FormatString => "##### Completion list\n\n- {0}\n\n";

        protected override IEnumerable<string> Extract(XElement el, ConversionContext context) {
            var cref = el.Attribute("cref")?.Value ?? "";
            return new[] {
                $"[{XmlToMarkdown.LastDotSegment(XmlToMarkdown.ExpandGenericNames(cref, null, context))}](#{XmlToMarkdown.MemberCrefAnchor(cref, context)})"
            };
        }
    }
}
