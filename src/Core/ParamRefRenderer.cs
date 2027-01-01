using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>paramref</c> as inline code.</summary>
    public sealed class ParamRefRenderer : TagRendererBase {
        public static ParamRefRenderer Instance { get; } = new();
        private ParamRefRenderer() { }

        public override string Tag => "paramref";
        protected override string FormatString => "`{0}`";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBody("name", el, context);
    }
}
