using Npgsql;

class DbTest
{
    public static void Test()
    {
        var conn = new NpgsqlConnection("Host=localhost; Port=5432; Database=messenger; Username=postgres; Password=pW2mjT8");

        conn.Open();
        Console.WriteLine("Підключення успішне!");
        conn.Close();
    }
}
