using ObserverDP;
using ObserverDP.FormForge;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Part A: YouTube channel ===");
        YouTubeChannel channel = new YouTubeChannel();

        IObserver user1 = new Subscriber("Umar");
        IObserver user2 = new Subscriber("Ali");
        IObserver user3 = new Subscriber("Ahmed");

        // Subscribe users
        channel.Subscribe(user1);
        channel.Subscribe(user2);
        channel.Subscribe(user3);

        // Upload video: all three are notified
        channel.UploadVideo("Observer Pattern in C#");

        // Ali leaves, so only two are notified
        channel.Unsubscribe(user2);
        channel.UploadVideo("Dependency Injection in C#");

        Console.WriteLine();
        Console.WriteLine("=== Part B: FormForge submission ===");
        Form contact = new Form("contact");
        WebhookObserver webhook = new WebhookObserver("https://example.com/hook");

        contact.Attach(new OwnerEmailObserver());
        contact.Attach(webhook);
        contact.Attach(new DashboardObserver());
        contact.Submit(new Submission("ali@example.com", "Hello"));

        contact.Detach(webhook);
        contact.Submit(new Submission("sara@example.com", "Hi"));
    }
}
