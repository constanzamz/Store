using Dapper;
using Store.Entities;
using Store.Persistence;


namespace Store.Repositories;

public class ProductRepository
{

    private readonly DbConnectionFactory factory;

    public ProductRepository(DbConnectionFactory factory)
    {
        this.factory = factory;

    }

    public async Task<IEnumerable<Product>> GetAll()
    { 
     using var connection = factory.Create();

        var sql = "SELECT* FROM Product";

        return await connection.QueryAsync<Product>(sql);

        //QueryAsync siempre devuelve una coleccion, aunque sea de un solo elemento


    }

    public async Task<Product?> GetById(int id)
    {
        using var connection = factory.Create();
        var sql = "SELECT * FROM Product WHERE ProductId = @Id";
        return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { Id = id });
    }
    
    public async Task<int?> Add(Product product)
    {

        using var connection = factory.Create();
        var sql = "INSERT INTO Product (Name, Price, Stock, SKU) VALUES (@Name, @Price, @Stock, @SKU);";
        return await connection.ExecuteAsync(sql, new {Name = product.Name, Price = product.Price, Stock = product.Stock, SKU = product.SKU});
        
    }

    public async Task<int?> Update(Product product)
    {
        using var connection = factory.Create();
        var sql = "UPDATE Product SET Name = @Name, Price = @Price, Stock = @Stock, SKU = @SKU WHERE ProductId = @ProductId;";
        return await connection.ExecuteAsync(sql, new {Name = product.Name, Price = product.Price, Stock = product.Stock, SKU = product.SKU, ProductId = product.ProductId});
    }


    public async Task<Product?> GetBySKU(string SKU)
    {
        using var connection = factory.Create();
        var sql = "SELECT * FROM Product WHERE SKU = @SKU";
        return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { SKU = SKU });

    }

    public async Task<Product?> Delete (string SKU)
    {

        using var connection = factory.Create();
        var sql = "UPDATE Product SET IsDeleted = 1 WHERE SKU = @SKU";
        return await connection.QuerySingleOrDefaultAsync<Product>(sql, new { SKU = SKU });

    }


}
