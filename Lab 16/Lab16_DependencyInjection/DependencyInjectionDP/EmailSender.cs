namespace DependencyInjectionDP
{
    internal class EmailSender : IMessageSender
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Email: " + message);
        }
    }
}
