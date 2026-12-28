
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SubscribeToThreadResponseDto
    {
        /// <summary>
        /// The agent follows the thread, and the message is on its way to `onMessage`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("subscribed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Subscribed { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscribeToThreadResponseDto" /> class.
        /// </summary>
        /// <param name="subscribed">
        /// The agent follows the thread, and the message is on its way to `onMessage`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SubscribeToThreadResponseDto(
            bool subscribed)
        {
            this.Subscribed = subscribed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscribeToThreadResponseDto" /> class.
        /// </summary>
        public SubscribeToThreadResponseDto()
        {
        }

    }
}