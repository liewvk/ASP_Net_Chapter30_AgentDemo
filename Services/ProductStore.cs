using AgentDemo.Models;
using Microsoft.Data.Sqlite;

namespace AgentDemo.Services;

public class ProductStore
{
    private readonly string _connection;

    public ProductStore(IWebHostEnvironment env)
    {
        var path = Path.Combine(env.ContentRootPath,
            "agent-products.db");
        _connection = new SqliteConnectionStringBuilder
        {
            DataSource = path
        }.ToString();
    }

    public void Initialize()
    {
        using var db = new SqliteConnection(_connection);
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY,
                Name TEXT NOT NULL,
                Category TEXT NOT NULL,
                PriceSen INTEGER NOT NULL,
                Stock INTEGER NOT NULL
            );
            INSERT OR IGNORE INTO Products VALUES
                (1, 'Wireless Mouse', 'Accessories',
                    5900, 12),
                (2, 'USB Keyboard', 'Accessories',
                    8900, 0),
                (3, 'Laptop Stand', 'Accessories',
                    4500, 8),
                (4, 'Webcam', 'Electronics',
                    12900, 5),
                (5, 'USB Hub', 'Electronics',
                    3900, 20);
            """;
        cmd.ExecuteNonQuery();
    }

    public List<ProductInfo> Search(string term)
    {
        if (string.IsNullOrWhiteSpace(term) ||
            term.Length > 80)
            throw new ArgumentException("Invalid term.");

        using var db = new SqliteConnection(_connection);
        db.Open();
        using var cmd = db.CreateCommand();
        cmd.CommandText = """
            SELECT Name, Category, PriceSen, Stock
            FROM Products
            WHERE instr(lower(Name), lower($term)) > 0
               OR instr(lower(Category), lower($term)) > 0
            ORDER BY Name
            LIMIT 20;
            """;
        cmd.Parameters.AddWithValue("$term", term.Trim());
        using var reader = cmd.ExecuteReader();
        var products = new List<ProductInfo>();
        while (reader.Read())
        {
            products.Add(new ProductInfo(
                reader.GetString(0), reader.GetString(1),
                reader.GetInt64(2) / 100m,
                reader.GetInt32(3)));
        }
        return products;
    }
}

