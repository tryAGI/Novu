
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class UpdateAgentIntegrationRequestDto
    {
        /// <summary>
        /// The integration identifier this link should point to (not the internal document _id).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("integrationIdentifier")]
        public string? IntegrationIdentifier { get; set; }

        /// <summary>
        /// Platform events Novu does not handle that are forwarded to the agent bridge. Available for agents connected through your own app.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("platformEvents")]
        public global::Novu.AgentIntegrationPlatformEventsDto? PlatformEvents { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgentIntegrationRequestDto" /> class.
        /// </summary>
        /// <param name="integrationIdentifier">
        /// The integration identifier this link should point to (not the internal document _id).
        /// </param>
        /// <param name="platformEvents">
        /// Platform events Novu does not handle that are forwarded to the agent bridge. Available for agents connected through your own app.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateAgentIntegrationRequestDto(
            string? integrationIdentifier,
            global::Novu.AgentIntegrationPlatformEventsDto? platformEvents)
        {
            this.IntegrationIdentifier = integrationIdentifier;
            this.PlatformEvents = platformEvents;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateAgentIntegrationRequestDto" /> class.
        /// </summary>
        public UpdateAgentIntegrationRequestDto()
        {
        }

    }
}