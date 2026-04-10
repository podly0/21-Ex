using Microsoft.Data.SqlClient;
using System.Configuration;
namespace ProductMaintenance.Models.DataLayer;

public class MMABooksDataAccess
{
    // the code to get the connection string
    private string ConnectionString => ConfigurationManager.ConnectionStrings["MMABooks"].ConnectionString;


    public Product? FindProduct(string productCode)
    {
        try
        {
            Product product = null!; // default return value

            // the code to get the product
            string sql = "SELECT ProductCode, Description, UnitPrice, OnHandQuantity, Rowversion columns" +
                "FROM Products WHERE ProductCode = @ProductCode";

            using SqlConnection connection = new SqlConnection(ConnectionString);
            using SqlCommand command = new SqlCommand(sql, connection);
           command.Parameters.AddWithValue("@ProductCode", productCode);
            connection.Open();

            using SqlDataReader reader = command.ExecuteReader(System.Data.CommandBehavior.SingleRow & System.Data.CommandBehavior.CloseConnection);

            if (reader.Read())
            {
                product = new Product
                {
                    ProductCode = reader["ProductCode"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    UnitPrice = (decimal)reader["UnitPrice"],
                    OnHandQuantity = (int)reader["OnHandQuantity"],
                    Rowversion = (byte[])reader["Rowversion"]
                };
               
            }

            return product;
        }
        catch(SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    public void AddProduct(Product product)
    {
        try
        {
            // the code to add the product
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    public void UpdateProduct(Product product)
    {
        try
        {
            // the code to update the product
        }
        catch (SqlException ex) 
        { 
            throw CreateDataAccessException(ex);
        }
    }

    public void RemoveProduct(Product product)
    {
        try
        {
            // the code to delete the product
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(ex);
        }
    }

    private DataAccessException CreateConcurrencyException(string status)
    {
        string msg = "";
        if (status.ToLower() == "deleted")
            msg = "Another user has deleted that record.";
        else
            msg = "Another user has updated that record.\n" +
            "The current database values will be displayed.";

        return new DataAccessException(msg, "Concurrency Error");
    }

    private DataAccessException CreateDataAccessException(SqlException ex)
    {
        string msg = "";
        foreach (SqlError error in ex.Errors)
        {
            msg += $"ERROR CODE {error.Number}: {error.Message}\n";
        }

        return new DataAccessException(msg, "Database Error");
    }

}
