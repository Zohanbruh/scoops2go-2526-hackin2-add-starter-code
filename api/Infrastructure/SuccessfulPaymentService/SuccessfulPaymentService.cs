using api.Dtos;
using api.Services.Required;

namespace api.Infrastructure.SuccessfulPaymentService;

public class SuccessfulPaymentService : IPaymentGateway
{
    public PaymentDTO ProcessPayment(OrderDTO orderDTO)
    {
        var transactionId = Guid.NewGuid().ToString();
        return new PaymentDTO(true, transactionId, "Payment successful.");
    }
}
