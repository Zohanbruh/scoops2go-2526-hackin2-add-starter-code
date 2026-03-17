namespace api.Dtos;

public record CheckoutDTO(
    bool Paid,
    string TransactionId,
    OrderDTO Order,
    DateTime EstimatedDeliveryTime
);
