namespace api.Dtos;

public record PaymentDTO(
    bool Success,
    string TransactionId,
    string Message
);
