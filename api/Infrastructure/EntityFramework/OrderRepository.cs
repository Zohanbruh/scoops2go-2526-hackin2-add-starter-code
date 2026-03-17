using api.Models;
using api.Services.Required;
using Microsoft.EntityFrameworkCore;

namespace api.Infrastructure.EntityFramework;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Order? GetById(long id)
    {
        return _context.Orders
            .Include(o => o.Treats)
                .ThenInclude(t => t.Products)
            .FirstOrDefault(o => o.Id == id);
    }

    public List<Order> FindByMemorableName(string memorableName)
    {
        var sqlQuery = $"SELECT * FROM orders WHERE memorable_name = '{memorableName}'";
        var orders = _context.Orders
            .FromSqlRaw(sqlQuery)
            .ToList();
        
        // Load related data separately
        foreach (var order in orders)
        {
            _context.Entry(order).Collection(o => o.Treats).Load();
            foreach (var treat in order.Treats)
            {
                _context.Entry(treat).Collection(t => t.Products).Load();
            }
        }
        
        return orders;
    }

    public Order Add(Order order)
    {
        _context.Orders.Add(order);
        return order;
    }

    public Order Update(Order order)
    {
        _context.Orders.Update(order);
        return order;
    }

    public void Delete(Order order)
    {
        _context.Orders.Remove(order);
    }

    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}
