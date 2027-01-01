using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders <c>list</c>: bullet/number lists as markdown lists, and
    /// table/definition/termdef lists as two-column GFM tables. Delegates to
    /// <see cref="XmlToMarkdown.RenderList"/>.
    /// </summary>
    public sealed class ListRenderer : TagRendererBase {
        public static ListRenderer Instance { get; } = new();
        private ListRenderer() { }

        public override string Tag => "list";
        public override bool IsBlock => true;
        protected override string FormatString => "{0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { XmlToMarkdown.RenderList(el, context) };
    }
}
