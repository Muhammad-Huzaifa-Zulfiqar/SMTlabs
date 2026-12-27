namespace ObserverDP
{
    // Concrete observer
    internal class Subscriber : IObserver
    {
        private readonly string name;

        public Subscriber(string name)
        {
            this.name = name;
        }

        public void Update(string video)
        {
            Console.WriteLine(name + " received notification: " + video);
        }
    }
}
