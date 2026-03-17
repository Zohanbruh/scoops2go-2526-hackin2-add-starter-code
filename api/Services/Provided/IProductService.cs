using api.Dtos;

namespace api.Services.Provided;

public interface IProductService
{
    List<ProductDTO> GetProducts();
    ProductDTO GetProductById(long id);
}
