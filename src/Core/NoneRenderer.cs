using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders the <c>member</c> fan-out's "none" case (an unrecognized member prefix):
    /// an empty string, so the member contributes nothing.
    /// </summary>
    public sealed class NoneRenderer : TagRendererBase {
        public static NoneRenderer Instance { get; } = new();
        private NoneRenderer() { }

        public override string Tag => "none";
        protected override string FormatString => "";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => new string[0];
    }
}
