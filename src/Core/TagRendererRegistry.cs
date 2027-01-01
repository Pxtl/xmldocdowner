using System;
using System.Collections.Generic;
using System.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Startup-built dispatch table of tag renderers. Each renderer is a singleton in its
    /// own file; <see cref="Renderers"/> is built by iterating every singleton and keying
    /// by its <see cref="TagRendererBase.Tag"/> name, so adding a renderer is a one-line
    /// entry in <see cref="All"/> (no hand-written dict entries, no shared format strings).
    /// <see cref="BlockElementNames"/> is derived from the renderers'
    /// <see cref="TagRendererBase.IsBlock"/> flags, so the old shared block-element list is
    /// gone. The fan-out name mapping (member/see/param) stays in
    /// <see cref="XmlToMarkdown"/> and resolves to these keys.
    /// </summary>
    public static class TagRendererRegistry {
        /// <summary>
        /// Structural elements that are block-level for whitespace purposes but have no
        /// renderer of their own: <c>assembly</c>/<c>members</c>/<c>member</c> are the
        /// containers the doc renderer walks, and <c>name</c> is the member fan-out's
        /// target. They were in the old shared block list and stay blocks so whitespace
        /// behavior is unchanged.
        /// </summary>
        static readonly string[] _StructuralBlockElements = {
            "assembly", "members", "member", "name",
        };

        // Explicit one-line-per-tag registration. Each renderer is a singleton in its own file.
        // The dict is keyed by each renderer's Tag, so order here does not matter.
        static readonly TagRendererBase[] All = {
            DocRenderer.Instance,
            BrRenderer.Instance,
            SeeAlsoRenderer.Instance,
            CompletionListRenderer.Instance,
            TypeRenderer.Instance,
            FieldRenderer.Instance,
            PropertyRenderer.Instance,
            MethodRenderer.Instance,
            EventRenderer.Instance,
            SummaryRenderer.Instance,
            ValueRenderer.Instance,
            RemarksRenderer.Instance,
            ExampleRenderer.Instance,
            ParaRenderer.Instance,
            CodeRenderer.Instance,
            ListRenderer.Instance,
            SeePageRenderer.Instance,
            SeeAnchorRenderer.Instance,
            FirstParamRenderer.Instance,
            FirstParamAfterTableRenderer.Instance,
            TypeParamRenderer.Instance,
            ParamRenderer.Instance,
            ParamRefRenderer.Instance,
            ExceptionRenderer.Instance,
            SafetyRenderer.Instance,
            ReturnsRenderer.Instance,
            CRenderer.Instance,
            NoneRenderer.Instance,
        };

        /// <summary>The name-keyed dispatch table, built at startup from all singletons.</summary>
        internal static readonly IReadOnlyDictionary<string, TagRendererBase> Renderers =
            All.ToDictionary(r => r.Tag, r => r, StringComparer.Ordinal);

        /// <summary>
        /// Block element names: every renderer that declares <see cref="TagRendererBase.IsBlock"/>
        /// plus the structural elements that have no renderer.
        /// </summary>
        internal static readonly HashSet<string> BlockElementNames =
            new HashSet<string>(All.Where(r => r.IsBlock).Select(r => r.Tag)
               .Concat(_StructuralBlockElements), StringComparer.Ordinal);
    }
}
