namespace api.Models;

public class Order
{
    public long Id { get; set; }

    public DateTime? OrderTime { get; set; }

    public decimal OrderTotal { get; set; }

    public decimal DeliveryCost { get; set; }

    public int? EstDeliveryMinutes { get; set; }

    public string? Promotion { get; set; }

    public string? MemorableName { get; set; }

    public List<Treat> Treats { get; set; } = new();

    public long? UserId { get; set; }

    public User? User { get; set; }

    public long? Version { get; set; }

    protected Order()
    {
        // For deserialization
    }

    public Order(DateTime orderTime, decimal orderTotal, decimal deliveryCost, int? estDeliveryMinutes, string? promotion, string? memorableName = null)
    {
        OrderTime = orderTime;
        OrderTotal = orderTotal;
        DeliveryCost = deliveryCost;
        EstDeliveryMinutes = estDeliveryMinutes;
        Promotion = promotion;
        MemorableName = memorableName;
    }
}
