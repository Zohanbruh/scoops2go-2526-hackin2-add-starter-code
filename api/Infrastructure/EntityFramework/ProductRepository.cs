using api.Models;
using api.Services.Required;
using Microsoft.EntityFrameworkCore;

namespace api.Infrastructure.EntityFramework;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Product? GetById(long id)
    {
        return _context.Products.Find(id);
    }

    public List<Product> GetAll()
    {
        return _context.Products.ToList();
    }
}
