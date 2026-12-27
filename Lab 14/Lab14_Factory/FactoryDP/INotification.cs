namespace FactoryDP
{
    // Product: the common type the client works with
    internal interface INotification
    {
        void Send(string message);
    }
}
