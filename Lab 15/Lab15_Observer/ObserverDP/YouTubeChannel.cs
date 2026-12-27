namespace ObserverDP
{
    // Subject: keeps a list of observers and notifies all of them
    internal class YouTubeChannel
    {
        private readonly List<IObserver> subscribers = new();

        public void Subscribe(IObserver observer)
        {
            subscribers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            subscribers.Remove(observer);
        }

        public void UploadVideo(string video)
        {
            Console.WriteLine("\nNew Video: " + video);

            foreach (var subscriber in subscribers)
            {
                subscriber.Update(video);
            }
        }
    }
}
