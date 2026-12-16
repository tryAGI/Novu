
#nullable enable

namespace Novu
{
    /// <summary>
    /// Twilio: `apiKey` authenticates with `apiKey` (API Key SID) and `secretKey` (API Key Secret) on behalf of `accountSid`. When omitted, `token` (Auth Token) is used. Amazon SES: `smtp` sends through SES SMTP with `user` and `password` (SMTP credentials) at `host`, or at the region's SES SMTP endpoint. When omitted, `apiKey` and `secretKey` (IAM access key) are used.
    /// </summary>
    public enum CredentialsDtoAuthMethod
    {
        /// <summary>
        /// `apiKey` authenticates with `apiKey` (API Key SID) and `secretKey` (API Key Secret) on behalf of `accountSid`. When omitted, `token` (Auth Token) is used. Amazon SES: `smtp` sends through SES SMTP with `user` and `password` (SMTP credentials) at `host`, or at the region's SES SMTP endpoint. When omitted, `apiKey` and `secretKey` (IAM access key) are used.
        /// </summary>
        ApiKey,
        /// <summary>
        /// `apiKey` authenticates with `apiKey` (API Key SID) and `secretKey` (API Key Secret) on behalf of `accountSid`. When omitted, `token` (Auth Token) is used. Amazon SES: `smtp` sends through SES SMTP with `user` and `password` (SMTP credentials) at `host`, or at the region's SES SMTP endpoint. When omitted, `apiKey` and `secretKey` (IAM access key) are used.
        /// </summary>
        Smtp,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CredentialsDtoAuthMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CredentialsDtoAuthMethod value)
        {
            return value switch
            {
                CredentialsDtoAuthMethod.ApiKey => "apiKey",
                CredentialsDtoAuthMethod.Smtp => "smtp",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CredentialsDtoAuthMethod? ToEnum(string value)
        {
            return value switch
            {
                "apiKey" => CredentialsDtoAuthMethod.ApiKey,
                "smtp" => CredentialsDtoAuthMethod.Smtp,
                _ => null,
            };
        }
    }
}