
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
        /// When the environment was locked to signed subscriber tokens: a Production environment created with them required. Members cannot turn it off.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("lockedAt")]
        public global::System.DateTime? LockedAt { get; set; }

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
        /// <param name="lockedAt">
        /// When the environment was locked to signed subscriber tokens: a Production environment created with them required. Members cannot turn it off.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SubscriberTokensSettingsDto(
            global::System.DateTime requiredAt,
            global::System.DateTime? lockedAt)
        {
            this.RequiredAt = requiredAt;
            this.LockedAt = lockedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscriberTokensSettingsDto" /> class.
        /// </summary>
        public SubscriberTokensSettingsDto()
        {
        }

    }
}