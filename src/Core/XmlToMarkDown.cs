using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    public static class XmlToMarkdown {
        public static string ToMarkDown(this string s) {
            return s.ToMarkDown(new ConversionContext {
                UnexpectedTagAction = UnexpectedTagActionEnum.Error,
                WarningLogger = new TextWriterWarningLogger(Console.Error)
            });
        }

        public static string ToMarkDown(this string s, ConversionContext context) {
            var xdoc = ParsePreservingWhitespace(s);
            return xdoc
                .ToMarkDown(context)
                .RemoveRedundantLineBreaks();
        }

        public static string ToMarkDown(this Stream s) {
            var xdoc = ParsePreservingWhitespace(s);
            return xdoc
                .ToMarkDown(new ConversionContext { UnexpectedTagAction = UnexpectedTagActionEnum.Error, WarningLogger = new TextWriterWarningLogger(Console.Error) })
                .RemoveRedundantLineBreaks();
        }

        /// <summary>
        /// Parses XML with <see cref="LoadOptions.PreserveWhitespace"/>: whitespace-only text
        /// nodes are kept so the HTML-style whitespace collapsing in <see cref="ToMarkDown"/>
        /// runs instead of the parser silently dropping them.
        /// </summary>
        public static XDocument ParsePreservingWhitespace(string xml) {
            return XDocument.Parse(xml, LoadOptions.PreserveWhitespace);
        }

        /// <summary>
        /// Stream overload of <see cref="ParsePreservingWhitespace(string)"/>.
        /// </summary>
        public static XDocument ParsePreservingWhitespace(Stream xml) {
            return XDocument.Load(xml, LoadOptions.PreserveWhitespace);
        }

        /// <summary>
        /// Read an xml documentation file, optionally filter its members by
        /// namespace, and convert it to markdown.
        /// </summary>
        public static string ToMarkDown(string xmlPath, ConversionContext context, IEnumerable<string> namespaces = null) {
            var xml = File.ReadAllText(xmlPath);
            var doc = ParsePreservingWhitespace(xml);
            FilterMembersByNamespace(doc, namespaces);
            return doc.Root.ToMarkDown(context);
        }

        /// <summary>
        /// Remove <c>member</c> elements whose namespace is not in
        /// <paramref name="namespaces"/>.  A null or empty list leaves the
        /// document unchanged.
        /// </summary>
        public static void FilterMembersByNamespace(XDocument doc, IEnumerable<string> namespaces) {
            if (namespaces == null) {
                return;
            }
            var set = new HashSet<string>(namespaces, StringComparer.Ordinal);
            if (set.Count == 0) {
                return;
            }
            foreach (var member in doc.Descendants("member").ToList()) {
                var name = member.Attribute("name")?.Value;
                if (name == null || set.Contains(GetMemberNamespace(name))) {
                    continue;
                }
                member.Remove();
            }
        }

        /// <summary>
        /// The namespace portion of an xml documentation member name
        /// (eg. "M:NS.Type.M(int)" -&gt; "NS").  Members with no namespace
        /// return the empty string.
        /// </summary>
        public static string GetMemberNamespace(string xmlDocMemberName) {
            var body = xmlDocMemberName;
            var colon = body.IndexOf(':');
            if (colon >= 0) {
                body = body.Substring(colon + 1);
            }
            var dot = body.IndexOf('.');
            return dot >= 0 ? body.Substring(0, dot) : string.Empty;
        }

        private static Dictionary<string, string> _MemberNamePrefixDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            ["F:"] = "Field",
            ["P:"] = "Property",
            ["T:"] = "Type",
            ["E:"] = "Event",
            ["M:"] = "Method",
        };

        /// <summary>
        /// Write out the given XML Node as Markdown. Recursive function used internally.
        /// </summary>
        /// <param name="node">The xml node to write out.</param>
        /// <param name="ConversionContext">The Conversion Context that will be passed around and manipulated over the course of the translation.</param>
        /// <returns>The converted markdown text.</returns>
        public static string ToMarkDown(this XNode node, ConversionContext context) {
            if (node is XDocument) {
                node = ((XDocument)node).Root;
            }

            string name;
            if (node.NodeType == XmlNodeType.Element) {
                var el = (XElement)node;
                name = el.Name.LocalName;
                if (name == "member") {
                    string expandedName = null;
                    if (!_MemberNamePrefixDict.TryGetValue(el.Attribute("name").Value.Substring(0, 2), out expandedName)) {
                        expandedName = "none";
                    }
                    name = expandedName.ToLowerInvariant();
                }
                if (name == "see") {
                    var anchor = el.Attribute("cref") != null && el.Attribute("cref").Value.StartsWith("!:#");
                    name = anchor ? "seeAnchor" : "seePage";
                }
                //treat first param/typeparam separately to add table headers.
                //When a table of either kind precedes it, open the new table on
                //a blank line so the tables do not merge into one malformed table.
                if (name == "param" || name == "typeparam") {
                    var prevSiblingName = node
                        .ElementsBeforeSelf()
                        .LastOrDefault()
                        ?.Name
                        ?.LocalName;
                    if (prevSiblingName != name) {
                        name = (prevSiblingName == "param" || prevSiblingName == "typeparam")
                            ? "firstparamAfterTable"
                            : "firstparam";
                    }
                }

                try {
                    var vals = TagRenderer.Dict[name].ValueExtractor(el, context).ToArray();
                    return string.Format(TagRenderer.Dict[name].FormatString, args: vals);
                } catch (KeyNotFoundException ex) {
                    var lineInfo = (IXmlLineInfo)node;
                    switch (context.UnexpectedTagAction) {
                        case UnexpectedTagActionEnum.Error:
                            throw new XmlException($@"Unknown element type ""{name}""", ex, lineInfo.LineNumber, lineInfo.LinePosition);
                        case UnexpectedTagActionEnum.Warn:
                            context.WarningLogger.LogWarning($@"Unknown element type ""{name}"" on line {lineInfo.LineNumber}, pos {lineInfo.LinePosition}");
                            break;
                        case UnexpectedTagActionEnum.Accept:
                            //do nothing;
                            break;
                        default:
                            throw new InvalidOperationException($"Unexpected {nameof(UnexpectedTagActionEnum)}");
                    }
                }
            }


            if (node.NodeType == XmlNodeType.Text) {
                //XML/HTML-style whitespace collapsing, done at the XML level (before any
                //markdown is produced): runs of whitespace collapse to a single space, and
                //whitespace at block boundaries is dropped. Whitespace between inline
                //elements is kept as a single space. Markdown whitespace in the output
                //therefore only ever comes from explicit tags (br, para) and the structural
                //format strings.
                var value = ((XText)node).Value;
                var prev = node.PreviousNode;
                var next = node.NextNode;
                var prevAsBlock = prev == null ? IsBlockElement(node.Parent) : IsBlockElement(prev);
                var nextAsBlock = next == null ? IsBlockElement(node.Parent) : IsBlockElement(next);
                var collapsed = _WhitespaceRegex.Replace(value, " ");
                var content = collapsed.Trim();
                if (content.Length == 0) {
                    return prevAsBlock || nextAsBlock ? "" : " ";
                }
                var keepLeading = !prevAsBlock && collapsed[0] == ' ';
                var keepTrailing = !nextAsBlock && collapsed[collapsed.Length - 1] == ' ';
                return (keepLeading ? " " : "") + content + (keepTrailing ? " " : "");
            }

            return "";
        }

        /// <summary>
        /// Raw element names whose rendering carries its own line structure (block-level in
        /// HTML terms). Whitespace adjacent to these is dropped; anything else (c, see,
        /// paramref, typeparamref, br, and unknown tags) is inline and keeps a single space.
        /// </summary>
        static readonly HashSet<string> _BlockElementNames = new HashSet<string>(StringComparer.Ordinal) {
            "doc", "assembly", "members", "member", "name",
            "summary", "value", "remarks", "example", "para", "code",
            "exception", "returns", "param", "typeparam", "seealso",
            "completionlist",
            "safety",
            "list",
        };

        static bool IsBlockElement(XNode node) {
            return node is XElement el && _BlockElementNames.Contains(el.Name.LocalName);
        }

        private static readonly Regex _PrefixReplacerRegex = new Regex(@"(^[A-Z]\:)");

        private static readonly Regex _TypeBacktickRegex = new Regex(@"^([A-Za-z_][A-Za-z0-9_]*)`(\d+)$");
        private static readonly Regex _MethodBacktickRegex = new Regex(@"^([A-Za-z_][A-Za-z0-9_]*)``(\d+)$");
        private static readonly Regex _OwnTypeParamRefRegex = new Regex(@"(?<![A-Za-z0-9_])``(\d+)");
        private static readonly Regex _EnclosingTypeParamRefRegex = new Regex(@"(?<![A-Za-z0-9_`])`(\d+)");

        internal static string[] ExtractNameAndBodyFromMember(XElement node, ConversionContext context) {
            // Expand CLR generic notation before the assembly namespace is stripped,
            // because the type parameter names are keyed by fully qualified name.
            var newName = ExpandGenericNames(node.Attribute("name").Value, node, context);
            newName = Regex.Replace(newName, $@":{Regex.Escape(context.AssemblyName)}\.", ":"); //remove leading namespace if it matches the assembly name
            //TODO: do same for function parameters
            newName = _PrefixReplacerRegex.Replace(newName, match => _MemberNamePrefixDict[match.Value] + " "); //expand prefixes into more verbose words for member.
            return new[]
               {
                    newName,
                    node.Nodes().ToMarkDown(context)
                };
        }

        /// <summary>
        /// Expands CLR generic notation in an xml documentation member name (with
        /// its leading "T:"/"M:"/etc. prefix) into C# angle-bracket form, using
        /// the type parameter names from <see cref="ConversionContext.TypeParameters"/>
        /// or, where the map does not have the entry, the member's own typeparam
        /// children: type arities (Name`1) become Name&lt;T&gt;, generic method
        /// names (Name``1) become Name&lt;K&gt;, and signature references become
        /// the referenced type parameter name.  One-backtick references address
        /// the enclosing type's type parameters; two-backtick references address
        /// the method's own type parameters.  Runs whose names are unknown are
        /// left in CLR form.
        /// </summary>
        internal static string ExpandGenericNames(string memberName, XElement member, ConversionContext context) {
            var colonIndex = memberName.IndexOf(':');
            if (colonIndex < 0) {
                return memberName;
            }
            var prefix = memberName.Substring(0, colonIndex + 1);
            var rest = memberName.Substring(colonIndex + 1);
            var parenIndex = rest.IndexOf('(');
            var namePart = parenIndex < 0 ? rest : rest.Substring(0, parenIndex);
            var signature = parenIndex < 0 ? "" : rest.Substring(parenIndex);

            var ownTypeParams = member == null
                ? Array.Empty<string>()
                : member.Elements("typeparam").Select(t => (string)t.Attribute("name")).ToArray();

            if (prefix == "T:") {
                return prefix + ExpandTypeName(namePart, ownTypeParams, true, context);
            }

            var dotIndex = namePart.LastIndexOf('.');
            var typeName = dotIndex < 0 ? null : namePart.Substring(0, dotIndex);
            var memberSegment = dotIndex < 0 ? namePart : namePart.Substring(dotIndex + 1);

            var expandedName = typeName == null
                ? ExpandMemberSegment(memberSegment, namePart, ownTypeParams, context)
                : ExpandTypeName(typeName, ownTypeParams, false, context) + "." + ExpandMemberSegment(memberSegment, namePart, ownTypeParams, context);

            return prefix + expandedName + ExpandSignature(signature, namePart, typeName, ownTypeParams, context);
        }

        static string ExpandTypeName(string typeName, string[] ownTypeParams, bool ownTypeParamsApply, ConversionContext context) {
            var segments = typeName.Split('.');
            var expanded = new string[segments.Length];
            for (var i = 0; i < segments.Length; i++) {
                var match = _TypeBacktickRegex.Match(segments[i]);
                if (match.Success) {
                    // Key is the original CLR name through this segment, as
                    // recorded in the context's type parameter map.
                    var key = string.Join(".", segments.Take(i + 1));
                    var names = LookupTypeParams(context, key);
                    if ((names == null || names.Length == 0) && ownTypeParamsApply && i == segments.Length - 1) {
                        names = ownTypeParams;
                    }
                    if (names != null && names.Length == int.Parse(match.Groups[2].Value)) {
                        expanded[i] = match.Groups[1].Value + "<" + string.Join(", ", names) + ">";
                        continue;
                    }
                }
                expanded[i] = segments[i];
            }
            return string.Join(".", expanded);
        }

        static string ExpandMemberSegment(string memberSegment, string memberName, string[] ownTypeParams, ConversionContext context) {
            var match = _MethodBacktickRegex.Match(memberSegment);
            if (!match.Success) {
                return memberSegment;
            }
            var names = LookupTypeParams(context, memberName);
            if ((names == null || names.Length == 0) && ownTypeParams.Length > 0) {
                names = ownTypeParams;
            }
            if (names != null && names.Length == int.Parse(match.Groups[2].Value)) {
                return match.Groups[1].Value + "<" + string.Join(", ", names) + ">";
            }
            return memberSegment;
        }

        static string ExpandSignature(string signature, string memberName, string typeName, string[] ownTypeParams, ConversionContext context) {
            if (signature.Length == 0) {
                return signature;
            }
            var ownNames = LookupTypeParams(context, memberName);
            if (ownNames == null || ownNames.Length == 0) {
                ownNames = ownTypeParams;
            }
            if (ownNames != null && ownNames.Length > 0) {
                signature = _OwnTypeParamRefRegex.Replace(signature, match => {
                    var index = int.Parse(match.Groups[1].Value);
                    return index < ownNames.Length ? ownNames[index] : match.Value;
                });
            }
            if (typeName != null) {
                var enclosingNames = LookupTypeParams(context, typeName);
                if (enclosingNames != null && enclosingNames.Length > 0) {
                    signature = _EnclosingTypeParamRefRegex.Replace(signature, match => {
                        var index = int.Parse(match.Groups[1].Value);
                        return index < enclosingNames.Length ? enclosingNames[index] : match.Value;
                    });
                }
            }
            return signature;
        }

        static string[] LookupTypeParams(ConversionContext context, string key) {
            return context?.TypeParameters != null && key != null && context.TypeParameters.TryGetValue(key, out var names) && names.Length > 0
                ? names
                : null;
        }



        internal static string[] ExtractNameAndBody(string att, XElement node, ConversionContext context) {
            return new[]
               {
                    node.Attribute(att)?.Value,
                    node.Nodes().ToMarkDown(context)
                };
        }

        /// <summary>
        /// Renders a <c>list</c> element as markdown. Bullet and number lists
        /// become markdown lists; table, definition, and termdef lists become
        /// two-column GFM tables (the listheader row as the header, one row per
        /// item). An unknown or missing type renders as a bulleted list.
        /// </summary>
        internal static string RenderList(XElement list, ConversionContext context) {
            var type = (list.Attribute("type")?.Value ?? "").Trim().ToLowerInvariant();
            switch (type) {
                case "number":
                    return string.Join("\n", list.Elements("item").Select((item, i) =>
                        $"{i + 1}. {item.Nodes().ToMarkDown(context).Trim()}"));
                case "table":
                case "definition":
                case "termdef":
                    return RenderTableList(list, context);
                default:
                    // bullet, and any unrecognized type
                    return string.Join("\n", list.Elements("item").Select(item =>
                        $"- {item.Nodes().ToMarkDown(context).Trim()}"));
            }
        }

        static string RenderTableList(XElement list, ConversionContext context) {
            var header = list.Element("listheader");
            var headerTerm = header?.Element("term")?.Nodes().ToMarkDown(context).Trim() ?? "";
            var headerDesc = header?.Element("description")?.Nodes().ToMarkDown(context).Trim() ?? "";
            var lines = new List<string> {
                $"| {headerTerm} | {headerDesc} |",
                "|-----|-----|",
            };
            foreach (var item in list.Elements("item")) {
                var term = item.Element("term")?.Nodes().ToMarkDown(context).Trim() ?? "";
                var desc = item.Element("description")?.Nodes().ToMarkDown(context).Trim() ?? "";
                lines.Add($"| {term} | {desc} |");
            }
            return string.Join("\n", lines);
        }

        /// <summary>
        /// The last dot-separated segment of an xml documentation member name
        /// (eg. "T:MyNamespace.Class1" becomes "Class1").
        /// </summary>
        internal static string LastDotSegment(string memberName) {
            var dot = memberName.LastIndexOf('.');
            return dot >= 0 ? memberName.Substring(dot + 1) : memberName;
        }

        /// <summary>
        /// The GitHub-style heading anchor for a heading title: lowercased, spaces
        /// become hyphens, and all other punctuation is dropped.
        /// </summary>
        internal static string ToHeadingAnchor(string headingTitle) {
            // The anchor format is not ours to define.  GitHub renders the heading and derives its in-page
            // anchor from the heading text with GitHub's own slugification, so we must replicate that
            // algorithm exactly for cross-references to resolve: lowercase, spaces become hyphens, and
            // every character that is not a letter, digit, hyphen, or underscore is dropped - punctuation
            // such as dots and parens is dropped, not converted.
            var title = headingTitle.ToLowerInvariant();
            var sb = new System.Text.StringBuilder();
            foreach (var c in title) {
                if (c == ' ') {
                    sb.Append('-');
                    continue;
                }
                if (char.IsLetterOrDigit(c) || c == '-' || c == '_') {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// The anchor of the heading a member with the given cref would render as,
        /// so <c>see</c> and <c>exception</c> links resolve to the generated heading.
        /// Same-assembly references render with the current context; cross-assembly
        /// targets are assumed to follow the namespace == assembly name convention
        /// the heading renderer already relies on.
        /// </summary>
        internal static string MemberCrefAnchor(string cref, ConversionContext context) {
            var colonIndex = cref.IndexOf(':');
            if (colonIndex < 0) {
                return ToHeadingAnchor(cref);
            }
            var name = cref.Substring(colonIndex + 1);
            // HACK: a cref belongs to the context document only when it is recognized
            // by prefix (assembly names may contain dots, e.g. "Example.Core").
            // Everything else is assumed cross-assembly, with the first dot-segment
            // as the target assembly name - there is no guarantee assembly names
            // match namespaces.  The intended design is multi-pass: determine each
            // member's target document first, then emit file-level links (see
            // TASK-031).
            var dot = name.IndexOf('.');
            var targetAssembly = name.StartsWith(context.AssemblyName + ".", StringComparison.Ordinal)
                ? context.AssemblyName
                : (dot >= 0 ? name.Substring(0, dot) : name);
            var targetContext = targetAssembly == context.AssemblyName
                ? context
                : context with { AssemblyName = targetAssembly };
            var member = new XElement("member", new XAttribute("name", cref));
            return ToHeadingAnchor(ExtractNameAndBodyFromMember(member, targetContext)[0]);
        }

        internal static string ToMarkDown(this IEnumerable<XNode> es, ConversionContext context) {
            return es.Aggregate("", (current, x) => current + x.ToMarkDown(context));
        }

        internal static string ToCodeBlock(this string s) {
            var lines = s.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var blank = lines[0].TakeWhile(x => x == ' ').Count() - 4;
            return string.Join("\n", lines.Select(x => new string(x.SkipWhile((y, i) => i < blank).ToArray()))).TrimEnd();
        }

        private static readonly Regex _WhitespaceRegex = new(@"\s+", RegexOptions.Compiled);

        /// <summary>
        /// Collapses runs of redundant blank lines produced by adjacent block format strings
        /// (e.g. summary's trailing newline run into remarks' leading one) to a single blank
        /// line. Safe for br ("  \n") and para ("\n\n") output: it only touches runs of three
        /// or more newlines.
        /// </summary>
        static string RemoveRedundantLineBreaks(this string s) {
            return Regex.Replace(s, @"\n\n\n+", "\n\n");
        }
    }
}
