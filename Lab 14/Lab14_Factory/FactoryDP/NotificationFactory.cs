namespace FactoryDP
{
    // Factory: the only place that knows which class to create
    internal static class NotificationFactory
    {
        public static INotification Create(string channel)
        {
            return channel.ToLowerInvariant() switch
            {
                "email" => new EmailNotification(),
                "sms" => new SmsNotification(),
                _ => throw new ArgumentException($"Unsupported channel: {channel}")
            };
        }
    }
}
