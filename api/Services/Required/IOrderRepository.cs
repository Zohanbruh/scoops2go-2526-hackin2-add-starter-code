using api.Models;

namespace api.Services.Required;

public interface IOrderRepository
{
    Order? GetById(long id);
    List<Order> FindByMemorableName(string query);
    Order Add(Order order);
    Order Update(Order order);
    void Delete(Order order);
    void SaveChanges();
}
