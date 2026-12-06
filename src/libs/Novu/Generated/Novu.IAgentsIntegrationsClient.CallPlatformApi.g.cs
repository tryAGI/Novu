#nullable enable

namespace Novu
{
    public partial interface IAgentsIntegrationsClient
    {
        /// <summary>
        /// Call the platform's API through an agent integration<br/>
        /// Calls the chat platform's own API (e.g. Slack `chat.unfurl`) with the credentials Novu holds for the integration. The platform's status and body come back unchanged. Available for agents connected through your own app, behind platform events.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="integrationIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.PlatformApiControllerCallPlatformApiResponse> CallPlatformApiAsync(
            string identifier,
            string integrationIdentifier,

            global::Novu.PlatformApiProxyRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Call the platform's API through an agent integration<br/>
        /// Calls the chat platform's own API (e.g. Slack `chat.unfurl`) with the credentials Novu holds for the integration. The platform's status and body come back unchanged. Available for agents connected through your own app, behind platform events.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="integrationIdentifier"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.AutoSDKHttpResponse<global::Novu.PlatformApiControllerCallPlatformApiResponse>> CallPlatformApiAsResponseAsync(
            string identifier,
            string integrationIdentifier,

            global::Novu.PlatformApiProxyRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Call the platform's API through an agent integration<br/>
        /// Calls the chat platform's own API (e.g. Slack `chat.unfurl`) with the credentials Novu holds for the integration. The platform's status and body come back unchanged. Available for agents connected through your own app, behind platform events.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="integrationIdentifier"></param>
        /// <param name="method">
        /// HTTP method sent to the platform.
        /// </param>
        /// <param name="path">
        /// Path relative to the platform's API root, e.g. `/chat.unfurl` on Slack. Novu sets the host.<br/>
        /// Example: /chat.unfurl
        /// </param>
        /// <param name="query">
        /// Query parameters (string values).
        /// </param>
        /// <param name="body">
        /// Request body, sent to the platform as JSON.
        /// </param>
        /// <param name="workspaceId">
        /// The workspace to act in (Slack `team_id`). Needed when the app is installed in several workspaces; otherwise the first installed workspace is used.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.PlatformApiControllerCallPlatformApiResponse> CallPlatformApiAsync(
            string identifier,
            string integrationIdentifier,
            global::Novu.PlatformApiProxyRequestDtoMethod method,
            string path,
            object? query = default,
            object? body = default,
            string? workspaceId = default,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}