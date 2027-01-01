using System.Collections.Generic;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Renders <c>param</c>/<c>typeparam</c> (fan-out, first row after a preceding param
    /// table): opens a new table on a blank line so the two tables do not merge.
    /// </summary>
    public sealed class FirstParamAfterTableRenderer : TagRendererBase {
        public static FirstParamAfterTableRenderer Instance { get; } = new();
        private FirstParamAfterTableRenderer() { }

        public override string Tag => "firstparamAfterTable";
        protected override string FormatString => "\n|Name | Description |\n|-----|------|\n|{0}: |{1}|\n";
        protected override IEnumerable<string> Extract(XElement el, ConversionContext context)
            => XmlToMarkdown.ExtractNameAndBody("name", el, context);
    }
}
