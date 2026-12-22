
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class RedactionFilteredFieldDto
    {
        /// <summary>
        /// Path of the value Filter replaced, from the root of the item.<br/>
        /// Example: payload.otp
        /// </summary>
        /// <example>payload.otp</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// The sensitive field entry the key matched.<br/>
        /// Example: otp
        /// </summary>
        /// <example>otp</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("word")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Word { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="RedactionFilteredFieldDto" /> class.
        /// </summary>
        /// <param name="path">
        /// Path of the value Filter replaced, from the root of the item.<br/>
        /// Example: payload.otp
        /// </param>
        /// <param name="word">
        /// The sensitive field entry the key matched.<br/>
        /// Example: otp
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public RedactionFilteredFieldDto(
            string path,
            string word)
        {
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Word = word ?? throw new global::System.ArgumentNullException(nameof(word));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="RedactionFilteredFieldDto" /> class.
        /// </summary>
        public RedactionFilteredFieldDto()
        {
        }

    }
}