
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AgentIntegrationPlatformEventsDto
    {
        /// <summary>
        /// Platform-native event types forwarded to the agent bridge as `onPlatformEvent` (e.g. Slack `link_shared`), or `["*"]` for every event Novu does not handle. An empty list forwards nothing.<br/>
        /// Example: [link_shared]
        /// </summary>
        /// <example>[link_shared]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("forward")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Forward { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIntegrationPlatformEventsDto" /> class.
        /// </summary>
        /// <param name="forward">
        /// Platform-native event types forwarded to the agent bridge as `onPlatformEvent` (e.g. Slack `link_shared`), or `["*"]` for every event Novu does not handle. An empty list forwards nothing.<br/>
        /// Example: [link_shared]
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AgentIntegrationPlatformEventsDto(
            global::System.Collections.Generic.IList<string> forward)
        {
            this.Forward = forward ?? throw new global::System.ArgumentNullException(nameof(forward));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AgentIntegrationPlatformEventsDto" /> class.
        /// </summary>
        public AgentIntegrationPlatformEventsDto()
        {
        }

    }
}