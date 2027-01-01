using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders a <c>member</c> fan-out to type: an "## Type" heading plus body.</summary>
    public sealed class TypeRenderer : TagRendererBase {
        public static TypeRenderer Instance { get; } = new();
        private TypeRenderer() { }

        public override string Tag => "type";
        protected override string FormatString => "## {0}\n\n{1}\n\n---\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBodyFromMember(el, context);
    }
}
