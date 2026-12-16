using Microsoft.Data.Sqlite;
using System.Data;
using System.Security.Cryptography;
using System.Reflection;

namespace Maison;

public record Session(long Id, string Username, string Role) { public bool IsAdmin => Role == "Admin"; }
public record BasketLine(long MenuId, string Name, long PriceCents, int Quantity);

public sealed class Database
{
    public string FilePath { get; }
    public Database()
    {
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Maison");
        Directory.CreateDirectory(directory);
        FilePath = Path.Combine(directory, "maison.db");
    }
    public SqliteConnection Open()
    {
        var c = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = FilePath, ForeignKeys = true }.ToString());
        c.Open(); return c;
    }
    static string Resource(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Maison.Database." + name) ?? throw new InvalidOperationException("SQL resource missing.");
        using var reader = new StreamReader(stream); return reader.ReadToEnd();
    }
    public void Initialize()
    {
        using var c = Open(); using var tx = c.BeginTransaction();
        using var version = c.CreateCommand(); version.Transaction = tx; version.CommandText = "PRAGMA user_version";
        var firstRun = Convert.ToInt64(version.ExecuteScalar()) == 0;
        using var cmd = c.CreateCommand(); cmd.Transaction = tx;
        cmd.CommandText = Resource("schema.sql"); cmd.ExecuteNonQuery();
        if (firstRun) { cmd.CommandText = Resource("seed.sql") + "\nPRAGMA user_version=1;"; cmd.ExecuteNonQuery(); }
        tx.Commit();
    }
    public static SqliteCommand Command(SqliteConnection c, string sql, params (string,object)[] args)
    {
        var cmd = c.CreateCommand(); cmd.CommandText = sql;
        foreach (var (name,value) in args) cmd.Parameters.AddWithValue(name,value);
        return cmd;
    }
    public DataTable Query(string sql, params (string,object)[] args)
    {
        using var c = Open(); using var cmd = Command(c,sql,args); using var r = cmd.ExecuteReader();
        var table = new DataTable(); for (int i = 0; i < r.FieldCount; i++) table.Columns.Add(r.GetName(i), typeof(object)); while (r.Read()) { var values = new object[r.FieldCount]; r.GetValues(values); table.Rows.Add(values); } return table;
    }
    public int Execute(string sql, params (string,object)[] args)
    { using var c = Open(); using var cmd = Command(c,sql,args); return cmd.ExecuteNonQuery(); }
    public long Scalar(string sql, params (string,object)[] args)
    { using var c = Open(); using var cmd = Command(c,sql,args); return Convert.ToInt64(cmd.ExecuteScalar()); }
}

public sealed class AuthService(Database db)
{
    static byte[] Derive(string password, byte[] salt) => Rfc2898DeriveBytes.Pbkdf2(password,salt,600000,HashAlgorithmName.SHA256,32);
    public void AddUser(string username,string password,string role)
    {
        username = username.Trim();
        if (username.Length is < 3 or > 40 || password.Length < 10) throw new ArgumentException("Use a username of 3â€“40 characters and a password of at least 10 characters.");
        if (role != "Admin" && role != "Staff") throw new ArgumentException("Invalid role.");
        var salt = RandomNumberGenerator.GetBytes(16);
        db.Execute("INSERT INTO Users(Username,PasswordHash,Salt,Role) VALUES($u,$h,$s,$r)",("$u",username),("$h",Convert.ToBase64String(Derive(password,salt))),("$s",Convert.ToBase64String(salt)),("$r",role));
    }
    public Session? Login(string username,string password)
    {
        var table = db.Query("SELECT Id,Username,PasswordHash,Salt,Role FROM Users WHERE Username=$u",("$u",username.Trim()));
        if (table.Rows.Count != 1) return null;
        var row = table.Rows[0];
        var expected = Convert.FromBase64String((string)row["PasswordHash"]);
        var actual = Derive(password,Convert.FromBase64String((string)row["Salt"]));
        return CryptographicOperations.FixedTimeEquals(expected,actual) ? new Session(Convert.ToInt64(row["Id"]),(string)row["Username"],(string)row["Role"]) : null;
    }
}

public sealed class OrderService(Database db, Session session)
{
    public long Create(long tableId,IReadOnlyList<BasketLine> basket)
    {
        if (basket.Count == 0) throw new ArgumentException("Add at least one menu item.");
        using var c = db.Open(); using var tx = c.BeginTransaction();
        using var order = Database.Command(c,"INSERT INTO Orders(TableId,UserId,CreatedAt) VALUES($t,$u,$d) RETURNING Id",("$t",tableId),("$u",session.Id),("$d",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
        order.Transaction=tx; long id=Convert.ToInt64(order.ExecuteScalar());
        foreach (var line in basket)
        {
            if (line.Quantity is < 1 or > 99) throw new ArgumentException("Quantity must be between 1 and 99.");
            using var item = Database.Command(c,"INSERT INTO OrderItems(OrderId,MenuItemId,Quantity,UnitPriceCents) SELECT $o,Id,$q,PriceCents FROM MenuItems WHERE Id=$m AND Active=1 AND PriceCents=$p",("$o",id),("$q",line.Quantity),("$m",line.MenuId),("$p",line.PriceCents));
            item.Transaction=tx;
            if(item.ExecuteNonQuery()!=1) throw new InvalidOperationException("Menu item changed or is unavailable. Refresh your basket.");
        }
        tx.Commit(); return id;
    }
    public void Close(long id,string status)
    {
        if(status != "Paid" && status != "Cancelled") throw new ArgumentException("Invalid status.");
        if(db.Execute("UPDATE Orders SET Status=$s WHERE Id=$id AND Status='Open'",("$s",status),("$id",id))!=1) throw new InvalidOperationException("Only open orders can be closed.");
    }
}

