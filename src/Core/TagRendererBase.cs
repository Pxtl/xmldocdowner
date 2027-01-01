using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Base class for all tag renderers. Each concrete renderer is a singleton in its own
    /// file; <see cref="TagRendererRegistry"/> builds the name-keyed dispatch table at
    /// startup by iterating every singleton and keying by <see cref="Tag"/>. Declaring
    /// <see cref="IsBlock"/> here lets the shared block-element set be derived from the
    /// registry instead of maintained by hand.
    /// </summary>
    public abstract class TagRendererBase {
        /// <summary>
        /// The XML tag name (or fan-out key, e.g. seePage/firstparam) this renderer
        /// matches. This is the registry key and part of the class API so startup
        /// discovery and the block-element derivation need no other per-tag metadata.
        /// </summary>
        public abstract string Tag { get; }

        /// <summary>
        /// Whether this tag is a block element (its rendering carries its own line
        /// structure). Drives whitespace handling: whitespace adjacent to a block
        /// element is dropped, anything else keeps a single space.
        /// </summary>
        public virtual bool IsBlock => false;

        /// <summary>The output format string applied to the values from <see cref="Extract"/>.</summary>
        protected abstract string FormatString { get; }

        /// <summary>Extracts the values to format for the given element.</summary>
        protected abstract IEnumerable<string> Extract(XElement el, ConversionContext context);

        /// <summary>Renders the element by formatting <see cref="Extract"/> with <see cref="FormatString"/>.</summary>
        internal string Render(XElement el, ConversionContext context) {
            return string.Format(FormatString, Extract(el, context).ToArray());
        }
    }
}
