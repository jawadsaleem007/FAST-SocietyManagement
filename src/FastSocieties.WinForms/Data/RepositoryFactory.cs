namespace FastSocieties.WinForms.Data;

public static class RepositoryFactory
{
    public static ISocietyRepository Create()
    {
        var connectionString = Environment.GetEnvironmentVariable("FAST_SMS_CONNECTION");
        if (!string.IsNullOrWhiteSpace(connectionString))
        {
            return new SqlServerSocietyRepository(connectionString);
        }

        return new InMemorySocietyRepository();
    }
}
