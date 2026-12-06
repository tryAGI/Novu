
#nullable enable

namespace Novu
{
    /// <summary>
    /// HTTP method sent to the platform.
    /// </summary>
    public enum PlatformApiProxyRequestDtoMethod
    {
        /// <summary>
        ///
        /// </summary>
        Delete,
        /// <summary>
        ///
        /// </summary>
        Get,
        /// <summary>
        ///
        /// </summary>
        Patch,
        /// <summary>
        ///
        /// </summary>
        Post,
        /// <summary>
        ///
        /// </summary>
        Put,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class PlatformApiProxyRequestDtoMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this PlatformApiProxyRequestDtoMethod value)
        {
            return value switch
            {
                PlatformApiProxyRequestDtoMethod.Delete => "DELETE",
                PlatformApiProxyRequestDtoMethod.Get => "GET",
                PlatformApiProxyRequestDtoMethod.Patch => "PATCH",
                PlatformApiProxyRequestDtoMethod.Post => "POST",
                PlatformApiProxyRequestDtoMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static PlatformApiProxyRequestDtoMethod? ToEnum(string value)
        {
            return value switch
            {
                "DELETE" => PlatformApiProxyRequestDtoMethod.Delete,
                "GET" => PlatformApiProxyRequestDtoMethod.Get,
                "PATCH" => PlatformApiProxyRequestDtoMethod.Patch,
                "POST" => PlatformApiProxyRequestDtoMethod.Post,
                "PUT" => PlatformApiProxyRequestDtoMethod.Put,
                _ => null,
            };
        }
    }
}