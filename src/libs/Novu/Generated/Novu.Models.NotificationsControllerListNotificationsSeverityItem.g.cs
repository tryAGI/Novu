
#nullable enable

namespace Novu
{
    /// <summary>
    ///
    /// </summary>
    public enum NotificationsControllerListNotificationsSeverityItem
    {
        /// <summary>
        ///
        /// </summary>
        High,
        /// <summary>
        ///
        /// </summary>
        Low,
        /// <summary>
        ///
        /// </summary>
        Medium,
        /// <summary>
        ///
        /// </summary>
        None,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class NotificationsControllerListNotificationsSeverityItemExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this NotificationsControllerListNotificationsSeverityItem value)
        {
            return value switch
            {
                NotificationsControllerListNotificationsSeverityItem.High => "high",
                NotificationsControllerListNotificationsSeverityItem.Low => "low",
                NotificationsControllerListNotificationsSeverityItem.Medium => "medium",
                NotificationsControllerListNotificationsSeverityItem.None => "none",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static NotificationsControllerListNotificationsSeverityItem? ToEnum(string value)
        {
            return value switch
            {
                "high" => NotificationsControllerListNotificationsSeverityItem.High,
                "low" => NotificationsControllerListNotificationsSeverityItem.Low,
                "medium" => NotificationsControllerListNotificationsSeverityItem.Medium,
                "none" => NotificationsControllerListNotificationsSeverityItem.None,
                _ => null,
            };
        }
    }
}