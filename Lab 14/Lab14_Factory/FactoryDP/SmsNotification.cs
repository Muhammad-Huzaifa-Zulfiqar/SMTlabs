namespace FactoryDP
{
    // Concrete product 2
    internal class SmsNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"SMS sent: {message}");
        }
    }
}
