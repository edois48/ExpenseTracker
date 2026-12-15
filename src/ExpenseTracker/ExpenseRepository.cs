using Microsoft.Data.Sqlite;

namespace ExpenseTracker;

public sealed class ExpenseRepository
{
    private readonly string _connectionString;

    public ExpenseRepository()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ExpenseTracker");
        Directory.CreateDirectory(folder);

        var databasePath = Path.Combine(folder, "expenses.db");
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();

        Initialize();
    }

    private void Initialize()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Expenses (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Date TEXT NOT NULL,
                Type TEXT NOT NULL,
                Category TEXT NOT NULL,
                Amount TEXT NOT NULL,
                Description TEXT NOT NULL
            );
            """;
        command.ExecuteNonQuery();
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    public void Add(Expense expense)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Expenses (Date, Type, Category, Amount, Description)
            VALUES ($date, $type, $category, $amount, $description);
            """;
        AddParameters(command, expense);
        command.ExecuteNonQuery();
    }

    public void Update(Expense expense)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Expenses
            SET Date = $date,
                Type = $type,
                Category = $category,
                Amount = $amount,
                Description = $description
            WHERE Id = $id;
            """;
        AddParameters(command, expense);
        command.Parameters.AddWithValue("$id", expense.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Expenses WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    public List<Expense> GetByMonth(int year, int month)
    {
        var result = new List<Expense>();
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT Id, Date, Type, Category, Amount, Description
            FROM Expenses
            WHERE substr(Date, 1, 7) = $month
            ORDER BY Date DESC, Id DESC;
            """;
        command.Parameters.AddWithValue("$month", $"{year:D4}-{month:D2}");

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(new Expense
            {
                Id = reader.GetInt32(0),
                Date = DateTime.Parse(reader.GetString(1)),
                Type = reader.GetString(2),
                Category = reader.GetString(3),
                Amount = decimal.Parse(reader.GetString(4)),
                Description = reader.GetString(5)
            });
        }

        return result;
    }

    private static void AddParameters(SqliteCommand command, Expense expense)
    {
        command.Parameters.AddWithValue("$date", expense.Date.ToString("yyyy-MM-dd"));
        command.Parameters.AddWithValue("$type", expense.Type);
        command.Parameters.AddWithValue("$category", expense.Category);
        command.Parameters.AddWithValue("$amount", expense.Amount.ToString(System.Globalization.CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$description", expense.Description);
    }
}
