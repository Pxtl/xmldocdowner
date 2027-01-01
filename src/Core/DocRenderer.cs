using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>Renders the <c>doc</c> root: the assembly heading plus every member.</summary>
    public sealed class DocRenderer : TagRendererBase {
        public static DocRenderer Instance { get; } = new();
        private DocRenderer() { }

        public override string Tag => "doc";
        public override bool IsBlock => true;
        protected override string FormatString => "# {0} #\n\n{1}\n\n";

        protected override IEnumerable<string> Extract(XElement x, ConversionContext context) {
            var assemblyName = x.Element("assembly").Element("name").Value;
            var members = x.Element("members").Elements("member").ToList();
            var typeParamsByMemberName = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (var m in members) {
                var name = m.Attribute("name")?.Value;
                // Only well-formed CLR member names (<kind>:<name>, eg. "T:PxtlCa.Foo")
                // carry a lookup key. Skip anything else.
                if (name == null || name.Length < 3 || name[1] != ':') {
                    continue;
                }
                var typeParams = m.Elements("typeparam").Select(t => (string)t.Attribute("name")).ToArray();
                if (typeParams.Length > 0) {
                    // Key by the name part only, without any signature,
                    // because lookups do not include it.
                    // Skip the leading member-kind char (T/M/P/etc.) and the colon.
                    var key = name.Substring(2);
                    // Methods/delegates carry a parameter-type signature in parens
                    // (eg. "Foo.Bar(System.Int32)"); lookups use the bare name, so stop at '('.
                    // Non-method members have no parens (parenIndex < 0) and keep the full name.
                    var parenIndex = key.IndexOf('(');
                    if (parenIndex >= 0) {
                        key = key.Substring(0, parenIndex);
                    }
                    typeParamsByMemberName[key] = typeParams;
                }
            }
            return new[] {
                assemblyName,
                members.ToMarkDown(context with {
                    AssemblyName = assemblyName,
                    TypeParameters = typeParamsByMemberName
                })
            };
        }
    }
}
