#nullable enable

namespace Novu
{
    public partial interface IEnvironmentsClient
    {
        /// <summary>
        /// Compare resources between environments<br/>
        /// Compares workflows and other resources between the development and target environments, returning detailed diff information including additions, modifications, and deletions. When authenticating with an API key, use the secret key of the target environment.
        /// </summary>
        /// <param name="targetEnvironmentId">
        /// Example: 6615943e7ace93b0540ae377
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.EnvironmentsControllerDiffEnvironmentResponse> DiffAsync(
            string targetEnvironmentId,

            global::Novu.DiffEnvironmentRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Compare resources between environments<br/>
        /// Compares workflows and other resources between the development and target environments, returning detailed diff information including additions, modifications, and deletions. When authenticating with an API key, use the secret key of the target environment.
        /// </summary>
        /// <param name="targetEnvironmentId">
        /// Example: 6615943e7ace93b0540ae377
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Novu.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.AutoSDKHttpResponse<global::Novu.EnvironmentsControllerDiffEnvironmentResponse>> DiffAsResponseAsync(
            string targetEnvironmentId,

            global::Novu.DiffEnvironmentRequestDto request,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Compare resources between environments<br/>
        /// Compares workflows and other resources between the development and target environments, returning detailed diff information including additions, modifications, and deletions. When authenticating with an API key, use the secret key of the target environment.
        /// </summary>
        /// <param name="targetEnvironmentId">
        /// Example: 6615943e7ace93b0540ae377
        /// </param>
        /// <param name="sourceEnvironmentId">
        /// Source environment ID. Only the Development environment is currently supported; defaults to Development if omitted.<br/>
        /// Example: 507f1f77bcf86cd799439011
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Novu.EnvironmentsControllerDiffEnvironmentResponse> DiffAsync(
            string targetEnvironmentId,
            string? sourceEnvironmentId = default,
            global::Novu.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}