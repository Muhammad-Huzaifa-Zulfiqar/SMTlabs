namespace DependencyInjectionDP
{
    // Abstraction that MessageService depends on
    internal interface IMessageSender
    {
        void SendMessage(string message);
    }
}
