using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>example</c> as an "Example:" heading plus the body.</summary>
    public sealed class ExampleRenderer : TagRendererBase {
        public static ExampleRenderer Instance { get; } = new();
        private ExampleRenderer() { }

        public override string Tag => "example";
        public override bool IsBlock => true;
        protected override string FormatString => "##### Example: {0}\n\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new[] { el.Nodes().ToMarkDown(context) };
    }
}
