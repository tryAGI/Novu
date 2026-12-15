
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class IntegrationVerificationErrorDto
    {
        /// <summary>
        /// What the provider said when it rejected the saved credentials.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// When the check ran, as an ISO 8601 date.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("checkedAt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CheckedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationVerificationErrorDto" /> class.
        /// </summary>
        /// <param name="message">
        /// What the provider said when it rejected the saved credentials.
        /// </param>
        /// <param name="checkedAt">
        /// When the check ran, as an ISO 8601 date.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public IntegrationVerificationErrorDto(
            string message,
            string checkedAt)
        {
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.CheckedAt = checkedAt ?? throw new global::System.ArgumentNullException(nameof(checkedAt));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="IntegrationVerificationErrorDto" /> class.
        /// </summary>
        public IntegrationVerificationErrorDto()
        {
        }

    }
}