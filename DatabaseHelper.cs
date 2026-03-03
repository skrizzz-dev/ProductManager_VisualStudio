using System;
using System.Data;
using System.Data.SqlClient;

public class DatabaseHelper
{
    private string connectionString = @"Server=DESKTOP-7LH9P1J\SQLEXPRESS;Database=ProductsDB;Integrated Security=True";

    public DataTable GetProducts()
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlDataAdapter adapter = new SqlDataAdapter("SELECT * FROM Products", conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }
    }

    public void AddProduct(string name, decimal price, string category)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();
            string query = "INSERT INTO Products (Name, Price, Category) VALUES (@Name, @Price, @Category)";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Price", price);
            cmd.Parameters.AddWithValue("@Category", category);
            cmd.ExecuteNonQuery();
        }
    }
}
