using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    public class TagRenderer {
        public TagRenderer(string formatString, Func<XElement, ConversionContext, IEnumerable<string>> valueExtractor) {
            FormatString = formatString;
            ValueExtractor = valueExtractor;
        }

        public string FormatString { get; } = "";

        public Func<
            XElement, //xml Element to extract from 
            ConversionContext, //context
            IEnumerable<string> //resultant list of values that will get used with formatString
        > ValueExtractor;

        public static Dictionary<string, TagRenderer> Dict { get; } = new Dictionary<String, TagRenderer>() {
            ["doc"] = new TagRenderer(
                "# {0} #\n\n{1}\n\n",
                (x, context) => {
                    var assemblyName = x.Element("assembly").Element("name").Value;
                    var members = x.Element("members").Elements("member").ToList();
                    var typeParameters = new Dictionary<string, string[]>(StringComparer.Ordinal);
                    foreach (var m in members) {
                        var name = m.Attribute("name")?.Value;
                        if (name == null || name.Length < 3 || name[1] != ':') {
                            continue;
                        }
                        var typeParams = m.Elements("typeparam").Select(t => (string)t.Attribute("name")).ToArray();
                        if (typeParams.Length > 0) {
                            // Key by the name part only, without any signature,
                            // because lookups do not include it.
                            var key = name.Substring(2);
                            var parenIndex = key.IndexOf('(');
                            if (parenIndex >= 0) {
                                key = key.Substring(0, parenIndex);
                            }
                            typeParameters[key] = typeParams;
                        }
                    }
                    return new[] {
                        assemblyName,
                        members.ToMarkDown(context with {
                            AssemblyName = assemblyName,
                            TypeParameters = typeParameters
                        })
                    };
                }
            ),
            ["br"] = new TagRenderer(
                "  \n",
                (x, context) => new string[0]
            ),
            ["seealso"] = new TagRenderer(
                "##### See also: {0}\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBody("cref", x, context)
            ),
            ["type"] = new TagRenderer(
                "## {0}\n\n{1}\n\n---\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBodyFromMember(x, context)
            ),
            ["field"] = new TagRenderer(
                "#### {0}\n\n{1}\n\n---\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBodyFromMember(x, context)
            ),
            ["property"] = new TagRenderer(
                "#### {0}\n\n{1}\n\n---\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBodyFromMember(x, context)
            ),
            ["method"] = new TagRenderer(
                "#### {0}\n\n{1}\n\n---\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBodyFromMember(x, context)
            ),
            ["event"] = new TagRenderer(
                "#### {0}\n\n{1}\n\n---\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBodyFromMember(x, context)
            ),
            ["summary"] = new TagRenderer(
                "{0}\n\n",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["value"] = new TagRenderer(
                "**Value**: {0}\n\n",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["remarks"] = new TagRenderer(
                "\n\n>{0}\n\n",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["example"] = new TagRenderer(
                "##### Example: {0}\n\n",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["para"] = new TagRenderer(
                "{0}\n\n",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["code"] = new TagRenderer(
                "\n\n###### {0} code\n\n```\n{1}\n```\n\n",
                (x, context) => new[] { x.Attribute("lang")?.Value ?? "", x.Value.ToCodeBlock() }
            ),
            ["seePage"] = new TagRenderer(
                "[{0}](#{1})",
                (x, context) => {
                    var cref = x.Attribute("cref")?.Value ?? "";
                    var label = x.Nodes().ToMarkDown(context).Trim();
                    return new[] { label.Length > 0 ? label : XmlToMarkdown.LastDotSegment(XmlToMarkdown.ExpandGenericNames(cref, null, context)), XmlToMarkdown.MemberCrefAnchor(cref, context) };
                }
            ),
            ["seeAnchor"] = new TagRenderer(
                "[{0}](#{1})",
                (x, context) => {
                    var cref = x.Attribute("cref")?.Value ?? "";
                    var anchor = cref.StartsWith("!:#") ? cref.Substring(3) : cref;
                    var label = x.Nodes().ToMarkDown(context).Trim();
                    return new[] { label.Length > 0 ? label : anchor, anchor.ToLowerInvariant() };
                }
            ),
            ["firstparam"] = new TagRenderer(
                "|Name | Description |\n|-----|------|\n|{0}: |{1}|\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBody("name", x, context)
            ),
            ["firstparamAfterTable"] = new TagRenderer(
                "\n|Name | Description |\n|-----|------|\n|{0}: |{1}|\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBody("name", x, context)
            ),
            ["typeparam"] = new TagRenderer(
                "|{0}: |{1}|\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBody("name", x, context)
            ),
            ["param"] = new TagRenderer(
                "|{0}: |{1}|\n",
                (x, context) => XmlToMarkdown.ExtractNameAndBody("name", x, context)
            ),
            ["paramref"] = new TagRenderer(
                "`{0}`",
                (x, context) => XmlToMarkdown.ExtractNameAndBody("name", x, context)
            ),
            ["exception"] = new TagRenderer(
                "[{0}](#{1}): {2}\n\n",
                (x, context) => {
                    var cref = x.Attribute("cref")?.Value ?? "";
                    return new[] { XmlToMarkdown.LastDotSegment(XmlToMarkdown.ExpandGenericNames(cref, null, context)), XmlToMarkdown.MemberCrefAnchor(cref, context), x.Nodes().ToMarkDown(context).Trim() };
                }
            ),
            ["returns"] = new TagRenderer(
                "**Returns**: {0}\n\n",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["c"] = new TagRenderer(
                "`{0}`",
                (x, context) => new[] { x.Nodes().ToMarkDown(context) }
            ),
            ["none"] = new TagRenderer(
                "",
                (x, context) => new string[0]
            ),
        };
    }
}
