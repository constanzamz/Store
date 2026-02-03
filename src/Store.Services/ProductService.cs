using Store.Entities;
using Store.Repositories;
using Store.Dto.Request;
using Store.Dto.Response;
namespace Store.Services;

public class ProductService
{

    private readonly ProductRepository repository;

    public ProductService(ProductRepository repository)
    {         this.repository = repository;
    }

    public async Task<BaseResponseGeneric<IEnumerable<ProductResponseDto>>> GetAll()
    {
        var productos = await repository.GetAll();
        var response = new BaseResponseGeneric<IEnumerable<ProductResponseDto>>();
        if (productos != null)
        {
            var _productos = new List<ProductResponseDto>();

            foreach (var product in productos)
            {
                if (product.IsDeleted != true)
                {
                    var product_data = new ProductResponseDto()
                    {
                        Name = product.Name,
                        Price = product.Price,
                        Stock = product.Stock,
                        SKU = product.SKU
                    };

                    _productos.Add(product_data);
                }

            }

            response.Success = true;
            response.Data = _productos;
            
            return response;
        }
        else
        {
            response.ErrorMessage = "No products found.";
            return response;
        }
    }
    
    public async Task<BaseResponseGeneric<ProductResponseDto>> GetById(int id)
    { 
        var response = new BaseResponseGeneric<ProductResponseDto>();

        var product = await repository.GetById(id);

        if (product != null)
        {
            if (product.IsDeleted != true) { 

            response.Success = true;
            response.Data = new ProductResponseDto()
            {
                Name = product.Name,
                Price = product.Price,
                Stock = product.Stock,
                SKU = product.SKU
            };
            return response;
            }
        }

        

        response.ErrorMessage = "Product not found.";
        return response;

    }

    public async Task<BaseResponseGeneric<ProductResponseDto>> Add(ProductRequestDto product)
    {

        var response = new BaseResponseGeneric<ProductResponseDto>();


        IEnumerable<Product> existingProducts = await repository.GetAll();

        foreach (Product _product in existingProducts)
        {
            if (product.SKU == _product.SKU)
            {
                response.ErrorMessage = "A product with the same SKU already exists.";
                return response;
            }
        }

        Product nuevo = new Product
        {
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            SKU = product.SKU
        };

        int? creado = await repository.Add(nuevo);

        if (creado > 0)
        {
            response.Success = true;
            response.Data = new ProductResponseDto()
            {
                Name = nuevo.Name,
                Price = nuevo.Price,
                Stock = nuevo.Stock,
                SKU = nuevo.SKU
            };

            return response;
        } else
        {
            response.ErrorMessage = "Failed to create the product.";
            return response;
        }
    }
    
    public async Task<BaseResponseGeneric<ProductResponseDto>> Update(ProductRequestDto product)
    {

        var response = new BaseResponseGeneric<ProductResponseDto>();

        var products = await repository.GetAll();
        

        foreach (var _product in products)
        {  
            if(product.SKU == _product.SKU)
            {
                if (_product.IsDeleted != true)
                {
                    _product.Name = product.Name;
                    _product.Price = product.Price;
                    _product.Stock = product.Stock;

                    var val = await repository.Update(_product);

                    if (val > 0)
                    {
                        response.Success = true;
                        response.Data = new ProductResponseDto()
                        {
                            Name = product.Name,
                            Price = product.Price,
                            Stock = product.Stock
                        };
                    }
                    return response;
                }
            }
           
        }

        response.ErrorMessage = "El producto que desea modificar no existe";
        return response;
        

    }

    public async Task<BaseResponseGeneric<ProductResponseDto>> Patch(string sku, ProductPatchRequestDto request)
    {
        var response = new BaseResponseGeneric<ProductResponseDto>();

        var product = await repository.GetBySKU(sku);

        if (product == null)
        {
            response.Success = false;
            response.ErrorMessage = "Producto no encontrado";
            return response;
        }

        
        if (request.Name != null)
            product.Name = request.Name;

        if (request.Price.HasValue)
            product.Price = request.Price.Value;

        if (request.Stock.HasValue)
            product.Stock = request.Stock.Value;


        await repository.Update(product);

        
        response.Success = true;
        response.Data =  new ProductResponseDto
        {
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            SKU = sku

        };
        return response;
    }

    public async Task<BaseResponseGeneric<ProductResponseDto>> Delete(string sku)
    {
        var response = new BaseResponseGeneric<ProductResponseDto>();

        var product = await repository.GetBySKU(sku);

        if (product != null)
        {
            if (product.IsDeleted is false)
            {
                product.IsDeleted = true;
                var cambio = await repository.Delete(sku);

                response.Data = new ProductResponseDto
                {
                    Name = product.Name,
                    Price = product.Price,
                    Stock = product.Stock,
                    SKU = sku

                };

                response.Success = true;
                return response;
            }
            
        }
        
            response.ErrorMessage = "El producto no se encuentra disponible";
            return response;
        
    }





}










