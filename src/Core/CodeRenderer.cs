using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>code</c> as a fenced code block under a "code" heading.</summary>
    public sealed class CodeRenderer : TagRendererBase {
        public static CodeRenderer Instance { get; } = new();
        private CodeRenderer() { }

        public override string Tag => "code";
        public override bool IsBlock => true;
        protected override string FormatString => "\n\n###### {0} code\n\n```\n{1}\n```\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Attribute("lang")?.Value ?? "", el.Value.ToCodeBlock() };
    }
}
