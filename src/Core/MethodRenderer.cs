using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders a <c>member</c> fan-out to method: a "#### Method" heading plus body.</summary>
    public sealed class MethodRenderer : TagRendererBase {
        public static MethodRenderer Instance { get; } = new();
        private MethodRenderer() { }

        public override string Tag => "method";
        protected override string FormatString => "#### {0}\n\n{1}\n\n---\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBodyFromMember(el, context);
    }
}
