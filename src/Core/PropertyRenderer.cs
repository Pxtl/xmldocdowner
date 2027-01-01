using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders a <c>member</c> fan-out to property: a "#### Property" heading plus body.</summary>
    public sealed class PropertyRenderer : TagRendererBase {
        public static PropertyRenderer Instance { get; } = new();
        private PropertyRenderer() { }

        public override string Tag => "property";
        protected override string FormatString => "#### {0}\n\n{1}\n\n---\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBodyFromMember(el, context);
    }
}
