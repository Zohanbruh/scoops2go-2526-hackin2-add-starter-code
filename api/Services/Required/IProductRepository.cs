using api.Models;

namespace api.Services.Required;

public interface IProductRepository
{
    Product? GetById(long id);
    List<Product> GetAll();
}
