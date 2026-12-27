using DependencyInjectionDP;
using DependencyInjectionDP.FormForge;
using Microsoft.Extensions.DependencyInjection;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Part A: Constructor injection by hand ===");
        IMessageSender sender = new EmailSender();
        MessageService service = new MessageService(sender);
        service.Notify();

        // Same service class, different dependency
        service = new MessageService(new SmsSender());
        service.Notify();

        Console.WriteLine();
        Console.WriteLine("=== Part B: FormForge with a DI container ===");
        ServiceCollection services = new ServiceCollection();
        services.AddSingleton<ISubmissionStore, InMemorySubmissionStore>();
        services.AddTransient<IMessageSender, EmailSender>();
        services.AddTransient<SubmissionService>();

        using ServiceProvider provider = services.BuildServiceProvider();

        // The container builds SubmissionService and injects both dependencies
        SubmissionService first = provider.GetRequiredService<SubmissionService>();
        first.Submit("ali@example.com", "Hello");

        SubmissionService second = provider.GetRequiredService<SubmissionService>();
        second.Submit("sara@example.com", "Hi");

        Console.WriteLine("Same service object? " + ReferenceEquals(first, second));
    }
}
