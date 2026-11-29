
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SubscriberTokensSettingsDto
    {
        /// <summary>
        /// When the environment started requiring signed subscriber tokens
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requiredAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime RequiredAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriberTokensSettingsDto" /> class.
        /// </summary>
        /// <param name="requiredAt">
        /// When the environment started requiring signed subscriber tokens
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SubscriberTokensSettingsDto(
            global::System.DateTime requiredAt)
        {
            this.RequiredAt = requiredAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriberTokensSettingsDto" /> class.
        /// </summary>
        public SubscriberTokensSettingsDto()
        {
        }

    }
}