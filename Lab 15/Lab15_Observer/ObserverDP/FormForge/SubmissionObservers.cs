namespace ObserverDP.FormForge
{
    // Concrete observer 1: emails the form owner
    internal class OwnerEmailObserver : ISubmissionObserver
    {
        public void OnSubmitted(string formName, Submission submission)
        {
            Console.WriteLine("  Email to owner: " + submission.Email +
                " wrote \"" + submission.Message + "\"");
        }
    }

    // Concrete observer 2: forwards the submission to a webhook URL
    internal class WebhookObserver : ISubmissionObserver
    {
        private readonly string url;

        public WebhookObserver(string url)
        {
            this.url = url;
        }

        public void OnSubmitted(string formName, Submission submission)
        {
            Console.WriteLine($"  Webhook POST to {url}");
        }
    }

    // Concrete observer 3: counts submissions for the dashboard
    internal class DashboardObserver : ISubmissionObserver
    {
        private int total;

        public void OnSubmitted(string formName, Submission submission)
        {
            total++;
            Console.WriteLine($"  Dashboard total: {total}");
        }
    }
}
