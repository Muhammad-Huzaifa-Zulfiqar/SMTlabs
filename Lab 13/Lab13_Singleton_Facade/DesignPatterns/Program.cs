using DesignPatterns;
using DesignPatterns.FormForge;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("=== Part A: Singleton (DatabaseConnection) ===");
        DatabaseConnection db1 = DatabaseConnection.GetInstance();
        DatabaseConnection db2 = DatabaseConnection.GetInstance();
        db1.ShowMessage();
        Console.WriteLine("Same object? " + ReferenceEquals(db1, db2));

        Console.WriteLine();
        Console.WriteLine("=== Part A: Facade (ATM) ===");
        ATMFacade atm = new ATMFacade();
        atm.WithdrawMoney(); // one simple method call

        Console.WriteLine();
        Console.WriteLine("=== Part B: Singleton (FormForge settings) ===");
        FormForgeSettings s1 = FormForgeSettings.Instance;
        FormForgeSettings s2 = FormForgeSettings.Instance;
        Console.WriteLine("Allowed domain: " + s1.AllowedDomain);
        Console.WriteLine("Same object? " + ReferenceEquals(s1, s2));

        Console.WriteLine();
        Console.WriteLine("=== Part B: Facade (FormForge submission) ===");
        SubmissionFacade form = new SubmissionFacade();
        Console.WriteLine(form.Submit("other.com", "ali@example.com"));
        Console.WriteLine(form.Submit("example.com", "bot@spam.test", "filled"));
        Console.WriteLine(form.Submit("example.com", "ali@example.com"));
        Console.WriteLine(form.Submit("example.com", "sara@example.com"));
    }
}
