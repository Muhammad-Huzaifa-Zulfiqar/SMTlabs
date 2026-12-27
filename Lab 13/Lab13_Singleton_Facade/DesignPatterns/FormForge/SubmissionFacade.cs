namespace DesignPatterns.FormForge
{
    // Facade: the client calls Submit() and does not see the four steps inside.
    internal class SubmissionFacade
    {
        private readonly DomainChecker domainChecker = new DomainChecker();
        private readonly SpamFilter spamFilter = new SpamFilter();
        private readonly SubmissionStore store = new SubmissionStore();
        private readonly OwnerNotifier notifier = new OwnerNotifier();

        public string Submit(string domain, string email, string honeypot = "")
        {
            if (!domainChecker.IsAllowed(domain))
                return "403 Forbidden";

            if (spamFilter.IsSpam(honeypot))
                return "200 OK (spam ignored)";

            if (store.IsQuotaReached())
                return "402 Quota reached";

            store.Save(email);
            notifier.Notify(email);
            return "200 OK";
        }
    }
}
