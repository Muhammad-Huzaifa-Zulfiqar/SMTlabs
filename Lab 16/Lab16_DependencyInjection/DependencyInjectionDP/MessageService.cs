namespace DependencyInjectionDP
{
    internal class MessageService
    {
        private readonly IMessageSender _sender;

        // Constructor injection: the sender is given from outside
        public MessageService(IMessageSender sender)
        {
            _sender = sender;
        }

        public void Notify()
        {
            _sender.SendMessage("Welcome to DI Pattern!");
        }
    }
}
