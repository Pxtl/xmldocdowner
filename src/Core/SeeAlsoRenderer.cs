using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>seealso</c> as a "See also:" heading with the cref.</summary>
    public sealed class SeeAlsoRenderer : TagRendererBase {
        public static SeeAlsoRenderer Instance { get; } = new();
        private SeeAlsoRenderer() { }

        public override string Tag => "seealso";
        public override bool IsBlock => true;
        protected override string FormatString => "##### See also: {0}\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBody("cref", el, context);
    }
}
