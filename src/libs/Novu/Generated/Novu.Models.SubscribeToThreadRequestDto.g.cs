
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class SubscribeToThreadRequestDto
    {
        /// <summary>
        /// The channel the message is in (Slack `channel`).<br/>
        /// Example: C0123456789
        /// </summary>
        /// <example>C0123456789</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("channelId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ChannelId { get; set; }

        /// <summary>
        /// The message to answer (Slack `ts`).<br/>
        /// Example: 1735290000.000100
        /// </summary>
        /// <example>1735290000.000100</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("messageId")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string MessageId { get; set; }

        /// <summary>
        /// The thread the message is in (Slack `thread_ts`). Leave it out when the message starts the thread.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threadId")]
        public string? ThreadId { get; set; }

        /// <summary>
        /// The workspace the message is in (Slack `team_id`). Needed when the app is installed in several.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaceId")]
        public string? WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscribeToThreadRequestDto" /> class.
        /// </summary>
        /// <param name="channelId">
        /// The channel the message is in (Slack `channel`).<br/>
        /// Example: C0123456789
        /// </param>
        /// <param name="messageId">
        /// The message to answer (Slack `ts`).<br/>
        /// Example: 1735290000.000100
        /// </param>
        /// <param name="threadId">
        /// The thread the message is in (Slack `thread_ts`). Leave it out when the message starts the thread.
        /// </param>
        /// <param name="workspaceId">
        /// The workspace the message is in (Slack `team_id`). Needed when the app is installed in several.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SubscribeToThreadRequestDto(
            string channelId,
            string messageId,
            string? threadId,
            string? workspaceId)
        {
            this.ChannelId = channelId ?? throw new global::System.ArgumentNullException(nameof(channelId));
            this.MessageId = messageId ?? throw new global::System.ArgumentNullException(nameof(messageId));
            this.ThreadId = threadId;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SubscribeToThreadRequestDto" /> class.
        /// </summary>
        public SubscribeToThreadRequestDto()
        {
        }

    }
}