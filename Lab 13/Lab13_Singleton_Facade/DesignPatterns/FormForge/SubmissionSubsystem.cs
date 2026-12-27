namespace DesignPatterns.FormForge
{
    // Subsystem classes: each one does a single job.
    internal class DomainChecker
    {
        public bool IsAllowed(string domain)
        {
            return domain == FormForgeSettings.Instance.AllowedDomain;
        }
    }

    internal class SpamFilter
    {
        // A real visitor never fills the hidden honeypot field.
        public bool IsSpam(string honeypot)
        {
            return honeypot != "";
        }
    }

    internal class SubmissionStore
    {
        private readonly List<string> emails = new List<string>();

        public bool IsQuotaReached()
        {
            return emails.Count >= FormForgeSettings.Instance.MonthlyQuota;
        }

        public void Save(string email)
        {
            emails.Add(email);
            Console.WriteLine("  Saved submission from " + email);
        }
    }

    internal class OwnerNotifier
    {
        public void Notify(string email)
        {
            Console.WriteLine("  Owner notified about " + email);
        }
    }
}
