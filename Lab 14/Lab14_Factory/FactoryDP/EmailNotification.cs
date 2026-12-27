namespace FactoryDP
{
    // Concrete product 1
    internal class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine($"Email sent: {message}");
        }
    }
}
