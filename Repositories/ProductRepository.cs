using Microsoft.Data.SqlClient;
using ProductManagementTest.Data;
using ProductManagementTest.Exceptions;
using ProductManagementTest.Models;
using System.Data;

namespace ProductManagementTest.Repositories;

public sealed class ProductRepository(SqlConnectionFactory connectionFactory, ILogger<ProductRepository> logger) : IProductRepository
{
    public async Task<(IReadOnlyList<Product> Items, int TotalItems)> GetPagedAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        try
        {
            var products = new List<Product>();
            await using var connection = connectionFactory.CreateConnection();
            await using var command = CreateCommand(connection, "dbo.Product_GetPaged");
            command.Parameters.Add("@PageNumber", SqlDbType.Int).Value = pageNumber;
            command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            var totalItemsParameter = command.Parameters.Add("@TotalItems", SqlDbType.Int);
            totalItemsParameter.Direction = ParameterDirection.Output;

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);
            while (await reader.ReadAsync(cancellationToken)) products.Add(MapProduct(reader));
            await reader.CloseAsync();

            var totalItems = totalItemsParameter.Value is int value ? value : 0;
            return (products, totalItems);
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException("Unable to retrieve products.", ex);
        }
    }

    public async Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = connectionFactory.CreateConnection();
            await using var command = CreateCommand(connection, "dbo.Product_GetById");
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
            return await reader.ReadAsync(cancellationToken) ? MapProduct(reader) : null;
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException($"Unable to retrieve product {id}.", ex);
        }
    }

    public async Task<int> CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = connectionFactory.CreateConnection();
            await using var command = CreateCommand(connection, "dbo.Product_Create");
            AddProductParameters(command, product);
            command.Parameters.Add("@Id", SqlDbType.Int).Direction = ParameterDirection.Output;
            await connection.OpenAsync(cancellationToken);
            await command.ExecuteNonQueryAsync(cancellationToken);
            return Convert.ToInt32(command.Parameters["@Id"].Value);
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException("Unable to create the product.", ex);
        }
    }

    public async Task<bool> UpdateAsync(
    Product product,
    CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = connectionFactory.CreateConnection();
            await using var command = CreateCommand(
                connection,
                "dbo.Product_Update");

            command.Parameters.Add("@Id", SqlDbType.Int).Value = product.Id;

            AddProductParameters(command, product);

            var rowsAffectedParameter = command.Parameters.Add(
                "@RowsAffected",
                SqlDbType.Int);

            rowsAffectedParameter.Direction = ParameterDirection.Output;

            await connection.OpenAsync(cancellationToken);

            await command.ExecuteNonQueryAsync(cancellationToken);

            return Convert.ToInt32(rowsAffectedParameter.Value) > 0;
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(
                $"Unable to update product {product.Id}.",
                ex);
        }
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await using var connection = connectionFactory.CreateConnection();
            await using var command = CreateCommand(
                connection,
                "dbo.Product_Delete");

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            var rowsAffectedParameter = command.Parameters.Add(
                "@RowsAffected",
                SqlDbType.Int);

            rowsAffectedParameter.Direction = ParameterDirection.Output;

            await connection.OpenAsync(cancellationToken);

            await command.ExecuteNonQueryAsync(cancellationToken);

            return rowsAffectedParameter.Value is int rowsAffected && rowsAffected > 0;
        }
        catch (SqlException ex)
        {
            throw CreateDataAccessException(
                $"Unable to delete product {id}.",
                ex);
        }
    }

    private DataAccessException CreateDataAccessException(string message, SqlException exception)
    {
        logger.LogError(exception, "SQL Server error {Number}: {Message}", exception.Number, exception.Message);
        return new DataAccessException(message, exception, exception.Number);
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string procedureName) => new()
    {
        Connection = connection,
        CommandText = procedureName,
        CommandType = CommandType.StoredProcedure
    };

    private static void AddProductParameters(SqlCommand command, Product product)
    {
        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = product.Name.Trim();
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = product.Description.Trim();
        command.Parameters.Add("@Price", SqlDbType.Decimal).Value = product.Price;
        command.Parameters["@Price"].Precision = 14;
        command.Parameters["@Price"].Scale = 2;
    }

    private static Product MapProduct(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(reader.GetOrdinal("Id")),
        Name = reader.GetString(reader.GetOrdinal("Name")),
        Description = reader.GetString(reader.GetOrdinal("Description")),
        Price = reader.GetDecimal(reader.GetOrdinal("Price")),
        CreatedDate = reader.GetDateTime(reader.GetOrdinal("CreatedDate"))
    };
}
