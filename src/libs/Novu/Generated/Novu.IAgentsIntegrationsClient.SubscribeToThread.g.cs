#nullable enable

namespace Novu
{
    public partial interface IAgentsIntegrationsClient
    {
        /// <summary>
        /// Make the agent follow a thread<br/>
        /// Starts a conversation from a channel message that did not mention the agent. The message goes to `onMessage`, and so does every later message in its thread, whatever the reply policy. Subscribing to the same message again does nothing. Slack only, for agents connected through your own app, behind platform events.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="integrationIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.ThreadSubscriptionsControllerSubscribeToThreadResponse> SubscribeToThreadAsync(
            string identifier,
            string integrationIdentifier,

            global::Novu.SubscribeToThreadRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Make the agent follow a thread<br/>
        /// Starts a conversation from a channel message that did not mention the agent. The message goes to `onMessage`, and so does every later message in its thread, whatever the reply policy. Subscribing to the same message again does nothing. Slack only, for agents connected through your own app, behind platform events.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="integrationIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.AutoSDKHttpResponse<global::Novu.ThreadSubscriptionsControllerSubscribeToThreadResponse>> SubscribeToThreadAsResponseAsync(
            string identifier,
            string integrationIdentifier,

            global::Novu.SubscribeToThreadRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Make the agent follow a thread<br/>
        /// Starts a conversation from a channel message that did not mention the agent. The message goes to `onMessage`, and so does every later message in its thread, whatever the reply policy. Subscribing to the same message again does nothing. Slack only, for agents connected through your own app, behind platform events.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="integrationIdentifier"></param>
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
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.ThreadSubscriptionsControllerSubscribeToThreadResponse> SubscribeToThreadAsync(
            string identifier,
            string integrationIdentifier,
            string channelId,
            string messageId,
            string? threadId = default,
            string? workspaceId = default,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}