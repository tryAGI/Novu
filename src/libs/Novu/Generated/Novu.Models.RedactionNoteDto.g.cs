
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RedactionNoteDto
    {
        /// <summary>
        /// Paths of the single values hidden from your role, which read "••••••". Keys and array indexes are joined with dots.<br/>
        /// Example: [subscriber.email]
        /// </summary>
        /// <example>[subscriber.email]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("hidden")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Hidden { get; set; }

        /// <summary>
        /// Paths of the objects hidden from your role whole: every value inside reads "••••••", the keys stay.<br/>
        /// Example: [payload]
        /// </summary>
        /// <example>[payload]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("wholeBlocks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> WholeBlocks { get; set; }

        /// <summary>
        /// Values replaced before Novu kept them, because their key matched a sensitive field.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("filtered")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Novu.RedactionFilteredFieldDto> Filtered { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RedactionNoteDto" /> class.
        /// </summary>
        /// <param name="hidden">
        /// Paths of the single values hidden from your role, which read "••••••". Keys and array indexes are joined with dots.<br/>
        /// Example: [subscriber.email]
        /// </param>
        /// <param name="wholeBlocks">
        /// Paths of the objects hidden from your role whole: every value inside reads "••••••", the keys stay.<br/>
        /// Example: [payload]
        /// </param>
        /// <param name="filtered">
        /// Values replaced before Novu kept them, because their key matched a sensitive field.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RedactionNoteDto(
            global::System.Collections.Generic.IList<string> hidden,
            global::System.Collections.Generic.IList<string> wholeBlocks,
            global::System.Collections.Generic.IList<global::Novu.RedactionFilteredFieldDto> filtered)
        {
            this.Hidden = hidden ?? throw new global::System.ArgumentNullException(nameof(hidden));
            this.WholeBlocks = wholeBlocks ?? throw new global::System.ArgumentNullException(nameof(wholeBlocks));
            this.Filtered = filtered ?? throw new global::System.ArgumentNullException(nameof(filtered));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RedactionNoteDto" /> class.
        /// </summary>
        public RedactionNoteDto()
        {
        }

    }
}