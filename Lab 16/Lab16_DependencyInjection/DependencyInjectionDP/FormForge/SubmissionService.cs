namespace DependencyInjectionDP.FormForge
{
    // Needs a store and a sender, but creates neither of them
    internal class SubmissionService
    {
        private readonly ISubmissionStore _store;
        private readonly IMessageSender _sender;

        public SubmissionService(ISubmissionStore store, IMessageSender sender)
        {
            _store = store;
            _sender = sender;
        }

        public void Submit(string email, string message)
        {
            int id = _store.Save(email, message);
            _sender.SendMessage($"Submission #{id} from {email}");
        }
    }
}
