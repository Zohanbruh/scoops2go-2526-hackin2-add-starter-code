using api.Dtos;

namespace api.Services.Provided;

public interface IOrderService
{
    OrderDTO GetOrderById(long id);
    List<OrderDTO> FindOrder(string memorableName);
    OrderDTO CreateOrder(OrderDTO incomingOrder);
    OrderDTO UpdateOrder(OrderDTO incomingOrder);
    CheckoutDTO CheckoutOrder(long orderId);
    void DeleteOrder(long orderId);
}
