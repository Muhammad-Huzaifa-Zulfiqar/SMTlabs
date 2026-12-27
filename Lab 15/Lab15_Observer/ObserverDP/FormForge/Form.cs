namespace ObserverDP.FormForge
{
    internal record Submission(string Email, string Message);

    // Observer: reacts when a form receives a submission
    internal interface ISubmissionObserver
    {
        void OnSubmitted(string formName, Submission submission);
    }

    // Subject: does not know what each observer does
    internal class Form
    {
        private readonly List<ISubmissionObserver> observers = new();

        public string Name { get; }

        public Form(string name)
        {
            Name = name;
        }

        public void Attach(ISubmissionObserver observer)
        {
            observers.Add(observer);
        }

        public void Detach(ISubmissionObserver observer)
        {
            observers.Remove(observer);
        }

        public void Submit(Submission submission)
        {
            Console.WriteLine($"\nForm '{Name}' received a submission");

            foreach (var observer in observers)
            {
                observer.OnSubmitted(Name, submission);
            }
        }
    }
}
