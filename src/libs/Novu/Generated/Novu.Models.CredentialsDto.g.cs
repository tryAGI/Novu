
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CredentialsDto
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKey")]
        public string? ApiKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("user")]
        public string? User { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secretKey")]
        public string? SecretKey { get; set; }

        /// <summary>
        /// Email webhook: how `secretKey` is interpreted when signing webhook calls. `text` signs with the raw UTF-8 bytes; `base64`/`hex` decode it to binary first (e.g. for AWS KMS).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hmacSecretKeyEncoding")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Novu.JsonConverters.CredentialsDtoHmacSecretKeyEncodingJsonConverter))]
        public global::Novu.CredentialsDtoHmacSecretKeyEncoding? HmacSecretKeyEncoding { get; set; }

        /// <summary>
        /// Twilio: `apiKey` authenticates with `apiKey` (API Key SID) and `secretKey` (API Key Secret) on behalf of `accountSid`. When omitted, `token` (Auth Token) is used. Amazon SES: `smtp` sends through SES SMTP with `user` and `password` (SMTP credentials) at `host`, or at the region's SES SMTP endpoint. When omitted, `apiKey` and `secretKey` (IAM access key) are used.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authMethod")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Novu.JsonConverters.CredentialsDtoAuthMethodJsonConverter))]
        public global::Novu.CredentialsDtoAuthMethod? AuthMethod { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("domain")]
        public string? Domain { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("password")]
        public string? Password { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("host")]
        public string? Host { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("port")]
        public string? Port { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secure")]
        public bool? Secure { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("region")]
        public string? Region { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accountSid")]
        public string? AccountSid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("messageProfileId")]
        public string? MessageProfileId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("token")]
        public string? Token { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("from")]
        public string? From { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("senderName")]
        public string? SenderName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("projectName")]
        public string? ProjectName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("applicationId")]
        public string? ApplicationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("clientId")]
        public string? ClientId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requireTls")]
        public bool? RequireTls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ignoreTls")]
        public bool? IgnoreTls { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tlsOptions")]
        public object? TlsOptions { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("baseUrl")]
        public string? BaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhookUrl")]
        public string? WebhookUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("redirectUrl")]
        public string? RedirectUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hmac")]
        public bool? Hmac { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("serviceAccount")]
        public string? ServiceAccount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ipPoolName")]
        public string? IpPoolName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("configurationSetName")]
        public string? ConfigurationSetName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiKeyRequestHeader")]
        public string? ApiKeyRequestHeader { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("secretKeyRequestHeader")]
        public string? SecretKeyRequestHeader { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("idPath")]
        public string? IdPath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("datePath")]
        public string? DatePath { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("apiToken")]
        public string? ApiToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authenticateByToken")]
        public bool? AuthenticateByToken { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("authenticationTokenKey")]
        public string? AuthenticationTokenKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("instanceId")]
        public string? InstanceId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alertUid")]
        public string? AlertUid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("title")]
        public string? Title { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("imageUrl")]
        public string? ImageUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("state")]
        public string? State { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("externalLink")]
        public string? ExternalLink { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("channelId")]
        public string? ChannelId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("phoneNumberIdentification")]
        public string? PhoneNumberIdentification { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("accessKey")]
        public string? AccessKey { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("appSid")]
        public string? AppSid { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("senderId")]
        public string? SenderId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tenantId")]
        public string? TenantId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("AppIOBaseUrl")]
        public string? AppIOBaseUrl { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("signingSecret")]
        public string? SigningSecret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outboundIntegrationId")]
        public string? OutboundIntegrationId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("outboundConnectedAt")]
        public string? OutboundConnectedAt { get; set; }

        /// <summary>
        /// ISO timestamp marking Layer-2 What's next completion (Connected badge + guide hide). WhatsApp Business: stamped on post-connect Access Token rotation or manual confirm.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("whatsNextCompletedAt")]
        public string? WhatsNextCompletedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("useFromAddressOverride")]
        public bool? UseFromAddressOverride { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fromAddressOverride")]
        public string? FromAddressOverride { get; set; }

        /// <summary>
        /// Agent default shared inbox slug prefix used in `{emailSlugPrefix}-{agentId}@&lt;shared-domain&gt;`. Only meaningful on the NovuAgent email integration.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("emailSlugPrefix")]
        public string? EmailSlugPrefix { get; set; }

        /// <summary>
        /// Claude Managed Agents: ID of the Anthropic environment tied to this integration. Hydrated by the API at integration provisioning time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("externalEnvironmentId")]
        public string? ExternalEnvironmentId { get; set; }

        /// <summary>
        /// Claude Managed Agents: ID of the Anthropic vault (`vlt_…`) tied to this integration. Hydrated by the API at integration provisioning time and used to push OAuth-completed MCP credentials to the per-vault credentials API.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("externalVaultId")]
        public string? ExternalVaultId { get; set; }

        /// <summary>
        /// Claude Managed Agents: id of the Anthropic workspace used in console deep links. Defaults to `'default'` (the Default Workspace). Set this when the API key is scoped to a custom workspace (e.g. `wrkspc_…`).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("externalWorkspaceId")]
        public string? ExternalWorkspaceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CredentialsDto" /> class.
        /// </summary>
        /// <param name="apiKey"></param>
        /// <param name="user"></param>
        /// <param name="secretKey"></param>
        /// <param name="hmacSecretKeyEncoding">
        /// Email webhook: how `secretKey` is interpreted when signing webhook calls. `text` signs with the raw UTF-8 bytes; `base64`/`hex` decode it to binary first (e.g. for AWS KMS).
        /// </param>
        /// <param name="authMethod">
        /// Twilio: `apiKey` authenticates with `apiKey` (API Key SID) and `secretKey` (API Key Secret) on behalf of `accountSid`. When omitted, `token` (Auth Token) is used. Amazon SES: `smtp` sends through SES SMTP with `user` and `password` (SMTP credentials) at `host`, or at the region's SES SMTP endpoint. When omitted, `apiKey` and `secretKey` (IAM access key) are used.
        /// </param>
        /// <param name="domain"></param>
        /// <param name="password"></param>
        /// <param name="host"></param>
        /// <param name="port"></param>
        /// <param name="secure"></param>
        /// <param name="region"></param>
        /// <param name="accountSid"></param>
        /// <param name="messageProfileId"></param>
        /// <param name="token"></param>
        /// <param name="from"></param>
        /// <param name="senderName"></param>
        /// <param name="projectName"></param>
        /// <param name="applicationId"></param>
        /// <param name="clientId"></param>
        /// <param name="requireTls"></param>
        /// <param name="ignoreTls"></param>
        /// <param name="tlsOptions"></param>
        /// <param name="baseUrl"></param>
        /// <param name="webhookUrl"></param>
        /// <param name="redirectUrl"></param>
        /// <param name="hmac"></param>
        /// <param name="serviceAccount"></param>
        /// <param name="ipPoolName"></param>
        /// <param name="configurationSetName"></param>
        /// <param name="apiKeyRequestHeader"></param>
        /// <param name="secretKeyRequestHeader"></param>
        /// <param name="idPath"></param>
        /// <param name="datePath"></param>
        /// <param name="apiToken"></param>
        /// <param name="authenticateByToken"></param>
        /// <param name="authenticationTokenKey"></param>
        /// <param name="instanceId"></param>
        /// <param name="alertUid"></param>
        /// <param name="title"></param>
        /// <param name="imageUrl"></param>
        /// <param name="state"></param>
        /// <param name="externalLink"></param>
        /// <param name="channelId"></param>
        /// <param name="phoneNumberIdentification"></param>
        /// <param name="accessKey"></param>
        /// <param name="appSid"></param>
        /// <param name="senderId"></param>
        /// <param name="tenantId"></param>
        /// <param name="appIOBaseUrl"></param>
        /// <param name="signingSecret"></param>
        /// <param name="outboundIntegrationId"></param>
        /// <param name="outboundConnectedAt"></param>
        /// <param name="whatsNextCompletedAt">
        /// ISO timestamp marking Layer-2 What's next completion (Connected badge + guide hide). WhatsApp Business: stamped on post-connect Access Token rotation or manual confirm.
        /// </param>
        /// <param name="useFromAddressOverride"></param>
        /// <param name="fromAddressOverride"></param>
        /// <param name="emailSlugPrefix">
        /// Agent default shared inbox slug prefix used in `{emailSlugPrefix}-{agentId}@&lt;shared-domain&gt;`. Only meaningful on the NovuAgent email integration.
        /// </param>
        /// <param name="externalEnvironmentId">
        /// Claude Managed Agents: ID of the Anthropic environment tied to this integration. Hydrated by the API at integration provisioning time.
        /// </param>
        /// <param name="externalVaultId">
        /// Claude Managed Agents: ID of the Anthropic vault (`vlt_…`) tied to this integration. Hydrated by the API at integration provisioning time and used to push OAuth-completed MCP credentials to the per-vault credentials API.
        /// </param>
        /// <param name="externalWorkspaceId">
        /// Claude Managed Agents: id of the Anthropic workspace used in console deep links. Defaults to `'default'` (the Default Workspace). Set this when the API key is scoped to a custom workspace (e.g. `wrkspc_…`).
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CredentialsDto(
            string? apiKey,
            string? user,
            string? secretKey,
            global::Novu.CredentialsDtoHmacSecretKeyEncoding? hmacSecretKeyEncoding,
            global::Novu.CredentialsDtoAuthMethod? authMethod,
            string? domain,
            string? password,
            string? host,
            string? port,
            bool? secure,
            string? region,
            string? accountSid,
            string? messageProfileId,
            string? token,
            string? from,
            string? senderName,
            string? projectName,
            string? applicationId,
            string? clientId,
            bool? requireTls,
            bool? ignoreTls,
            object? tlsOptions,
            string? baseUrl,
            string? webhookUrl,
            string? redirectUrl,
            bool? hmac,
            string? serviceAccount,
            string? ipPoolName,
            string? configurationSetName,
            string? apiKeyRequestHeader,
            string? secretKeyRequestHeader,
            string? idPath,
            string? datePath,
            string? apiToken,
            bool? authenticateByToken,
            string? authenticationTokenKey,
            string? instanceId,
            string? alertUid,
            string? title,
            string? imageUrl,
            string? state,
            string? externalLink,
            string? channelId,
            string? phoneNumberIdentification,
            string? accessKey,
            string? appSid,
            string? senderId,
            string? tenantId,
            string? appIOBaseUrl,
            string? signingSecret,
            string? outboundIntegrationId,
            string? outboundConnectedAt,
            string? whatsNextCompletedAt,
            bool? useFromAddressOverride,
            string? fromAddressOverride,
            string? emailSlugPrefix,
            string? externalEnvironmentId,
            string? externalVaultId,
            string? externalWorkspaceId)
        {
            this.ApiKey = apiKey;
            this.User = user;
            this.SecretKey = secretKey;
            this.HmacSecretKeyEncoding = hmacSecretKeyEncoding;
            this.AuthMethod = authMethod;
            this.Domain = domain;
            this.Password = password;
            this.Host = host;
            this.Port = port;
            this.Secure = secure;
            this.Region = region;
            this.AccountSid = accountSid;
            this.MessageProfileId = messageProfileId;
            this.Token = token;
            this.From = from;
            this.SenderName = senderName;
            this.ProjectName = projectName;
            this.ApplicationId = applicationId;
            this.ClientId = clientId;
            this.RequireTls = requireTls;
            this.IgnoreTls = ignoreTls;
            this.TlsOptions = tlsOptions;
            this.BaseUrl = baseUrl;
            this.WebhookUrl = webhookUrl;
            this.RedirectUrl = redirectUrl;
            this.Hmac = hmac;
            this.ServiceAccount = serviceAccount;
            this.IpPoolName = ipPoolName;
            this.ConfigurationSetName = configurationSetName;
            this.ApiKeyRequestHeader = apiKeyRequestHeader;
            this.SecretKeyRequestHeader = secretKeyRequestHeader;
            this.IdPath = idPath;
            this.DatePath = datePath;
            this.ApiToken = apiToken;
            this.AuthenticateByToken = authenticateByToken;
            this.AuthenticationTokenKey = authenticationTokenKey;
            this.InstanceId = instanceId;
            this.AlertUid = alertUid;
            this.Title = title;
            this.ImageUrl = imageUrl;
            this.State = state;
            this.ExternalLink = externalLink;
            this.ChannelId = channelId;
            this.PhoneNumberIdentification = phoneNumberIdentification;
            this.AccessKey = accessKey;
            this.AppSid = appSid;
            this.SenderId = senderId;
            this.TenantId = tenantId;
            this.AppIOBaseUrl = appIOBaseUrl;
            this.SigningSecret = signingSecret;
            this.OutboundIntegrationId = outboundIntegrationId;
            this.OutboundConnectedAt = outboundConnectedAt;
            this.WhatsNextCompletedAt = whatsNextCompletedAt;
            this.UseFromAddressOverride = useFromAddressOverride;
            this.FromAddressOverride = fromAddressOverride;
            this.EmailSlugPrefix = emailSlugPrefix;
            this.ExternalEnvironmentId = externalEnvironmentId;
            this.ExternalVaultId = externalVaultId;
            this.ExternalWorkspaceId = externalWorkspaceId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CredentialsDto" /> class.
        /// </summary>
        public CredentialsDto()
        {
        }

    }
}