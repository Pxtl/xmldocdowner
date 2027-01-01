using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders a <c>member</c> fan-out to field: a "#### Field" heading plus body.</summary>
    public sealed class FieldRenderer : TagRendererBase {
        public static FieldRenderer Instance { get; } = new();
        private FieldRenderer() { }

        public override string Tag => "field";
        protected override string FormatString => "#### {0}\n\n{1}\n\n---\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBodyFromMember(el, context);
    }
}
