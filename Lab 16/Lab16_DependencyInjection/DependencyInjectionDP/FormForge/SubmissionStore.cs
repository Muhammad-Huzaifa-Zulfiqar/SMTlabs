namespace DependencyInjectionDP.FormForge
{
    internal interface ISubmissionStore
    {
        int Save(string email, string message);
    }

    // Keeps submissions in memory; a database version could replace it
    internal class InMemorySubmissionStore : ISubmissionStore
    {
        private readonly List<string> rows = new();

        public int Save(string email, string message)
        {
            rows.Add(email + ": " + message);
            return rows.Count;
        }
    }
}
