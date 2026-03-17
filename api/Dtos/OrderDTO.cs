namespace api.Dtos;

public record OrderDTO(
    long OrderId,
    DateTime? OrderTime,
    decimal OrderTotal,
    decimal DeliveryCost,
    int? EstDeliveryMinutes,
    string? Promotion,
    string? MemorableName,
    List<TreatDTO> BasketItems
);
