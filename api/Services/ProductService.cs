using api.Dtos;
using api.Models;
using api.Services.Required;
using api.Services.Provided;

namespace api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public ProductDTO GetProductById(long id)
    {
        var product = _productRepository.GetById(id);
        
        if (product == null)
        {
            throw new KeyNotFoundException($"Product not found with id {id}");
        }

        return MapToDto(product);
    }

    public List<ProductDTO> GetProducts()
    {
        var products = _productRepository.GetAll();
        return products.Select(MapToDto).ToList();
    }

    private static ProductDTO MapToDto(Product product)
    {
        return new ProductDTO(
            product.Id,
            product.Name,
            product.Price,
            product.Description ?? string.Empty,
            product.Ingredients,
            product.ProductType.ToString()
        );
    }
}
