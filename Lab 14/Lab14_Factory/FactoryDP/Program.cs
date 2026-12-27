using FactoryDP;
using FactoryDP.FormForge;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Part A: Notification factory ===");
        // The client asks the factory for an object and never uses 'new' itself
        INotification notifier = NotificationFactory.Create("email");
        notifier.Send("Your order has shipped!");

        notifier = NotificationFactory.Create("sms");
        notifier.Send("Your order has shipped!");

        try
        {
            NotificationFactory.Create("fax");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

        Console.WriteLine();
        Console.WriteLine("=== Part B: FormForge field validators ===");
        CheckField("text", "Hello");
        CheckField("email", "ali@example.com");
        CheckField("email", "ali.example.com");
        CheckField("number", "42");
        CheckField("number", "forty");
    }

    private static void CheckField(string fieldType, string value)
    {
        IFieldValidator validator = FieldValidatorFactory.Create(fieldType);
        string result = validator.IsValid(value) ? "valid" : "invalid";
        Console.WriteLine($"{fieldType} field \"{value}\": {result}");
    }
}
