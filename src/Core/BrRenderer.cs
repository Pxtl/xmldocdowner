using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders <c>br</c> as a markdown hard line break (two trailing spaces + newline).</summary>
    public sealed class BrRenderer : TagRendererBase {
        public static BrRenderer Instance { get; } = new();
        private BrRenderer() { }

        public override string Tag => "br";
        protected override string FormatString => "  \n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new string[0];
    }
}
