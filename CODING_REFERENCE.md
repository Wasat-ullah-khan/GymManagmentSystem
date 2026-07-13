# Coding Reference Guide

## Connection String Pattern

Always use this format for SQL Server connections:

```csharp
string conString = "Server=YOUR_SERVER_NAME;Database=GymManagementDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;";
```

**Replace `YOUR_SERVER_NAME` with your actual server name.**

Common values:
- `localhost` or `.` (default instance)
- `.\SQLEXPRESS` (SQL Server Express)
- `WIN-V8QTVHJSO2F` (example from reference project)

## Project Structure

```
WinFormsApp1/
├── Forms/          # All form files
├── Models/         # Data models/classes
├── Data/           # Database access layer (ADO.NET)
├── Utilities/      # Helper classes
└── Images/         # Member photos, icons
```

## Coding Standards

### 1. Database Connection Pattern

```csharp
using (SqlConnection con = new SqlConnection(conString))
{
    con.Open();
    string query = "SELECT * FROM Member";
    SqlCommand cmd = new SqlCommand(query, con);
    // Execute query
}
```

Always use `using` statements for connections.

### 2. DataGridView with DataAdapter

```csharp
SqlDataAdapter adapter;
DataTable dt;
SqlCommandBuilder builder;

// Load data
string query = "SELECT * FROM Member";
SqlConnection con = new SqlConnection(conString);
SqlCommand cmd = new SqlCommand(query, con);
adapter = new SqlDataAdapter(cmd);
builder = new SqlCommandBuilder(adapter);
dt = new DataTable();
adapter.Fill(dt);
dataGridView1.DataSource = dt;
```

### 3. Insert with Parameters (Prevent SQL Injection)

```csharp
string query = "INSERT INTO Member (FirstName, LastName, Phone) VALUES (@fname, @lname, @phone)";
using (SqlConnection con = new SqlConnection(conString))
{
    con.Open();
    using (SqlCommand cmd = new SqlCommand(query, con))
    {
        cmd.Parameters.AddWithValue("@fname", txtFirstName.Text);
        cmd.Parameters.AddWithValue("@lname", txtLastName.Text);
        cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
        
        int rows = cmd.ExecuteNonQuery();
        if (rows > 0)
            MessageBox.Show("Record added successfully!");
    }
}
```

**Always use parameterized queries. Never use string interpolation for user input.**

### 4. Update Data

```csharp
string query = "UPDATE Member SET FirstName=@fname, LastName=@lname WHERE MemberID=@id";
using (SqlConnection con = new SqlConnection(conString))
{
    con.Open();
    using (SqlCommand cmd = new SqlCommand(query, con))
    {
        cmd.Parameters.AddWithValue("@fname", txtFirstName.Text);
        cmd.Parameters.AddWithValue("@lname", txtLastName.Text);
        cmd.Parameters.AddWithValue("@id", memberId);
        
        cmd.ExecuteNonQuery();
    }
}
```

### 5. Delete Data

```csharp
string query = "DELETE FROM Member WHERE MemberID=@id";
using (SqlConnection con = new SqlConnection(conString))
{
    con.Open();
    using (SqlCommand cmd = new SqlCommand(query, con))
    {
        cmd.Parameters.AddWithValue("@id", memberId);
        cmd.ExecuteNonQuery();
    }
}
```

### 6. Search Pattern

```csharp
string query = "SELECT * FROM Member WHERE FirstName LIKE @search OR LastName LIKE @search";
using (SqlConnection con = new SqlConnection(conString))
{
    SqlCommand cmd = new SqlCommand(query, con);
    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");
    
    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
    DataTable dt = new DataTable();
    adapter.Fill(dt);
    dataGridView1.DataSource = dt;
}
```

## Important Rules

1. **Never hardcode connection strings in forms** — Store in a central configuration or utility class
2. **Always use parameterized queries** — Prevents SQL injection
3. **Use `using` statements** — Ensures proper disposal of database objects
4. **Close connections** — Or use `using` to auto-close
5. **Handle exceptions** — Wrap database code in try-catch blocks
6. **Keep UI separate from data logic** — Move queries to a Data layer eventually
7. **Use meaningful variable names** — `con`, `cmd`, `adapter`, `dt` are acceptable abbreviations
8. **Check `ExecuteNonQuery()` return value** — Returns number of affected rows
9. **Use `ExecuteScalar()` for single values** — Like COUNT, MAX, or single column returns
10. **Use `ExecuteReader()` for read-only forward-only data** — More efficient than DataAdapter for large datasets

## Form Naming Convention

- `LoginForm.cs` — Login screen
- `DashboardForm.cs` — Main dashboard
- `MemberListForm.cs` — View all members
- `MemberAddForm.cs` — Add new member
- `MemberEditForm.cs` — Edit existing member

## Common Pitfalls to Avoid

❌ String interpolation with user input:
```csharp
string query = $"SELECT * FROM Member WHERE FirstName='{txtName.Text}'"; // VULNERABLE
```

✅ Use parameters instead:
```csharp
string query = "SELECT * FROM Member WHERE FirstName=@name";
cmd.Parameters.AddWithValue("@name", txtName.Text);
```

❌ Not closing connections:
```csharp
SqlConnection con = new SqlConnection(conString);
con.Open(); // Never closed!
```

✅ Use `using`:
```csharp
using (SqlConnection con = new SqlConnection(conString))
{
    con.Open();
} // Auto-closed
```

## Next Steps

As the project grows:
1. Move connection string to a `DatabaseConfig` class
2. Create a `MemberRepository` class for all Member CRUD operations
3. Create model classes (`User.cs`, `Member.cs`)
4. Implement proper error handling and logging
5. Replace plain-text passwords with BCrypt hashing
