
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class PlatformApiProxyResponseDto
    {
        /// <summary>
        /// The platform's HTTP status.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Status { get; set; }

        /// <summary>
        /// `content-type`, `retry-after` and rate-limit headers from the platform (string values).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("headers")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Headers { get; set; }

        /// <summary>
        /// The platform's response body, unchanged (parsed when it is JSON).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("body")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required object Body { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformApiProxyResponseDto" /> class.
        /// </summary>
        /// <param name="status">
        /// The platform's HTTP status.
        /// </param>
        /// <param name="headers">
        /// `content-type`, `retry-after` and rate-limit headers from the platform (string values).
        /// </param>
        /// <param name="body">
        /// The platform's response body, unchanged (parsed when it is JSON).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PlatformApiProxyResponseDto(
            double status,
            object headers,
            object body)
        {
            this.Status = status;
            this.Headers = headers ?? throw new global::System.ArgumentNullException(nameof(headers));
            this.Body = body ?? throw new global::System.ArgumentNullException(nameof(body));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PlatformApiProxyResponseDto" /> class.
        /// </summary>
        public PlatformApiProxyResponseDto()
        {
        }

    }
}