namespace ObserverDP
{
    // Observer: anyone who wants to be told about a new video
    internal interface IObserver
    {
        void Update(string video);
    }
}
