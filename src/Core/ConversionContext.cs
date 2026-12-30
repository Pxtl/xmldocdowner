using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PxtlCa.XmlCommentMarkDownGenerator {
    /// <summary>
    /// Helper internal class for the Node conversion
    /// </summary>
    public record class ConversionContext {
        /// <summary>
        /// Warning log writer.  Throws exceptions if null.
        /// </summary>
        public IWarningLogger WarningLogger { get; init; }
        /// <summary>
        /// The name of the assembly the current object is defined within.  Must
        /// be set before passing this context to the xml object's processor.
        /// </summary>
        public string AssemblyName { get; init; }
        /// <summary>
        /// What to do if an unexpected XML tag is found.
        /// </summary>
        public UnexpectedTagActionEnum UnexpectedTagAction { get; init; } = UnexpectedTagActionEnum.Error;
        /// <summary>
        /// Type parameter names for each generic type and generic method in the
        /// source document, keyed by fully qualified xml documentation member name
        /// (without the leading "T:"/"M:"/etc. prefix).  Used to render CLR
        /// generic notation (backtick + arity) in C# angle-bracket form.  May be
        /// null when the document shape does not provide the names.
        /// </summary>
        public IReadOnlyDictionary<string, string[]> TypeParameters { get; init; }
    }
}
