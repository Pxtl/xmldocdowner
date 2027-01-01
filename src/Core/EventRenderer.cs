using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders a <c>member</c> fan-out to event: a "#### Event" heading plus body.</summary>
    public sealed class EventRenderer : TagRendererBase {
        public static EventRenderer Instance { get; } = new();
        private EventRenderer() { }

        public override string Tag => "event";
        protected override string FormatString => "#### {0}\n\n{1}\n\n---\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBodyFromMember(el, context);
    }
}
