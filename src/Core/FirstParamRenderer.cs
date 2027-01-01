using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders <c>param</c>/<c>typeparam</c> (fan-out, first row): opens the parameter
    /// table with its header.
    /// </summary>
    public sealed class FirstParamRenderer : TagRendererBase {
        public static FirstParamRenderer Instance { get; } = new();
        private FirstParamRenderer() { }

        public override string Tag => "firstparam";
        protected override string FormatString => "|Name | Description |\n|-----|------|\n|{0}: |{1}|\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBody("name", el, context);
    }
}
