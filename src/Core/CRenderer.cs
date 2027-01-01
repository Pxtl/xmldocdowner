using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>c</c> as inline code.</summary>
    public sealed class CRenderer : TagRendererBase {
        public static CRenderer Instance { get; } = new();
        private CRenderer() { }

        public override string Tag => "c";
        protected override string FormatString => "`{0}`";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
