namespace DesignPatterns
{
    // Singleton: only one object of this class can ever exist.
    internal class DatabaseConnection
    {
        // Holds the single instance
        private static DatabaseConnection? instance;

        // Private constructor: no other class can use 'new'
        private DatabaseConnection()
        {
            Console.WriteLine("Database Connected!");
        }

        // Public method to access the instance
        public static DatabaseConnection GetInstance()
        {
            if (instance == null)
            {
                instance = new DatabaseConnection();
            }

            return instance;
        }

        public void ShowMessage()
        {
            Console.WriteLine("Using Database Connection");
        }
    }
}
