#nullable enable

namespace Novu
{
    public partial interface IAgentsIntegrationsClient
    {
        /// <summary>
        /// Update an agent integration<br/>
        /// Update which integration a link points to (by integration **identifier**, not the internal _id), and which platform events Novu forwards to the agent bridge as `onPlatformEvent`.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="agentIntegrationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.AgentIntegrationsControllerUpdateAgentIntegrationResponse> Update2Async(
            string identifier,
            string agentIntegrationId,

            global::Novu.UpdateAgentIntegrationRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an agent integration<br/>
        /// Update which integration a link points to (by integration **identifier**, not the internal _id), and which platform events Novu forwards to the agent bridge as `onPlatformEvent`.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="agentIntegrationId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.AutoSDKHttpResponse<global::Novu.AgentIntegrationsControllerUpdateAgentIntegrationResponse>> Update2AsResponseAsync(
            string identifier,
            string agentIntegrationId,

            global::Novu.UpdateAgentIntegrationRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update an agent integration<br/>
        /// Update which integration a link points to (by integration **identifier**, not the internal _id), and which platform events Novu forwards to the agent bridge as `onPlatformEvent`.
        /// </summary>
        /// <param name="identifier"></param>
        /// <param name="agentIntegrationId"></param>
        /// <param name="integrationIdentifier">
        /// The integration identifier this link should point to (not the internal document _id).
        /// </param>
        /// <param name="platformEvents">
        /// Platform events Novu does not handle that are forwarded to the agent bridge. Available for agents connected through your own app.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.AgentIntegrationsControllerUpdateAgentIntegrationResponse> Update2Async(
            string identifier,
            string agentIntegrationId,
            string? integrationIdentifier = default,
            global::Novu.AgentIntegrationPlatformEventsDto? platformEvents = default,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}