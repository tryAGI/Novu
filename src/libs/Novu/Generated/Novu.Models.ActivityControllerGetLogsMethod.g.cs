
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public enum ActivityControllerGetLogsMethod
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
    public static class ActivityControllerGetLogsMethodExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ActivityControllerGetLogsMethod value)
        {
            return value switch
            {
                ActivityControllerGetLogsMethod.Delete => "DELETE",
                ActivityControllerGetLogsMethod.Get => "GET",
                ActivityControllerGetLogsMethod.Patch => "PATCH",
                ActivityControllerGetLogsMethod.Post => "POST",
                ActivityControllerGetLogsMethod.Put => "PUT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ActivityControllerGetLogsMethod? ToEnum(string value)
        {
            return value switch
            {
                "DELETE" => ActivityControllerGetLogsMethod.Delete,
                "GET" => ActivityControllerGetLogsMethod.Get,
                "PATCH" => ActivityControllerGetLogsMethod.Patch,
                "POST" => ActivityControllerGetLogsMethod.Post,
                "PUT" => ActivityControllerGetLogsMethod.Put,
                _ => null,
            };
        }
    }
}