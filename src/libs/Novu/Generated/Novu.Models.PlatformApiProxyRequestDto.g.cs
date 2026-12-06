
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PlatformApiProxyRequestDto
    {
        /// <summary>
        /// HTTP method sent to the platform.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("method")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Novu.JsonConverters.PlatformApiProxyRequestDtoMethodJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Novu.PlatformApiProxyRequestDtoMethod Method { get; set; }

        /// <summary>
        /// Path relative to the platform's API root, e.g. `/chat.unfurl` on Slack. Novu sets the host.<br/>
        /// Example: /chat.unfurl
        /// </summary>
        /// <example>/chat.unfurl</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("path")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Path { get; set; }

        /// <summary>
        /// Query parameters (string values).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("query")]
        public object? Query { get; set; }

        /// <summary>
        /// Request body, sent to the platform as JSON.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("body")]
        public object? Body { get; set; }

        /// <summary>
        /// The workspace to act in (Slack `team_id`). Needed when the app is installed in several workspaces; otherwise the first installed workspace is used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspaceId")]
        public string? WorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformApiProxyRequestDto" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlatformApiProxyRequestDto(
            global::Novu.PlatformApiProxyRequestDtoMethod method,
            string path,
            object? query,
            object? body,
            string? workspaceId)
        {
            this.Method = method;
            this.Path = path ?? throw new global::System.ArgumentNullException(nameof(path));
            this.Query = query;
            this.Body = body;
            this.WorkspaceId = workspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformApiProxyRequestDto" /> class.
        /// </summary>
        public PlatformApiProxyRequestDto()
        {
        }

    }
}