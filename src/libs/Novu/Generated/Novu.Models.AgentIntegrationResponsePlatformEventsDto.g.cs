
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentIntegrationResponsePlatformEventsDto
    {
        /// <summary>
        /// Event types forwarded to the bridge as `onPlatformEvent`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("forward")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Forward { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIntegrationResponsePlatformEventsDto" /> class.
        /// </summary>
        /// <param name="forward">
        /// Event types forwarded to the bridge as `onPlatformEvent`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentIntegrationResponsePlatformEventsDto(
            global::System.Collections.Generic.IList<string> forward)
        {
            this.Forward = forward ?? throw new global::System.ArgumentNullException(nameof(forward));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIntegrationResponsePlatformEventsDto" /> class.
        /// </summary>
        public AgentIntegrationResponsePlatformEventsDto()
        {
        }

    }
}