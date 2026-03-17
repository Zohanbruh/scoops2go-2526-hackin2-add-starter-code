using api.Dtos;

namespace api.Services.Required;

public interface IPaymentGateway
{
    PaymentDTO ProcessPayment(OrderDTO orderDTO);
}
