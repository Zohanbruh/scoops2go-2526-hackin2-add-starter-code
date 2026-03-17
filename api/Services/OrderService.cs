using api.Dtos;
using api.Models;
using api.Services.Required;
using api.Services.Provided;

namespace api.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly IPaymentGateway _paymentGateway;
    private readonly IDateTimeProvider _dateTimeProvider;

    public OrderService(IOrderRepository orderRepository, IProductRepository productRepository, IPaymentGateway paymentGateway, IDateTimeProvider dateTimeProvider)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _paymentGateway = paymentGateway;
        _dateTimeProvider = dateTimeProvider;
    }

    public OrderDTO GetOrderById(long id)
    {
        var order = _orderRepository.GetById(id);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order not found with id {id}");
        }

        return MapToDto(order);
    }

    public List<OrderDTO> FindOrder(string memorableName)
    {
        var orders = _orderRepository.FindByMemorableName(memorableName);
        return orders.Select(MapToDto).ToList();
    }

    public OrderDTO CreateOrder(OrderDTO incomingOrder)
    {
        var order = new Order(
            // Set authoritative server time at checkout
            _dateTimeProvider.UtcNow,
            0, // Will be calculated
            0, // Will be calculated
            null,
            incomingOrder.Promotion,
            null // MemorableName will be set at checkout
        );

        // Build treats from incoming DTO
        var treats = new List<Treat>();
        if (incomingOrder.BasketItems != null)
        {
            foreach (var treatDto in incomingOrder.BasketItems)
            {
                var treat = new Treat();
                var productIds = treatDto.Products?.Select(p => p.ProductId).ToList() ?? new List<long>();

                var products = new List<Product>();
                foreach (var productId in productIds)
                {
                    var product = _productRepository.GetById(productId);
                    if (product == null)
                    {
                        throw new KeyNotFoundException($"Product not found with id {productId}");
                    }
                    products.Add(product);
                }

                treat.Products = products;
                treats.Add(treat);
            }
        }

        order.Treats = treats;

        // Validate basket size
        int basketSize = order.Treats.Count;
        if (!ValidateBasketSize(basketSize))
        {
            throw new InvalidOperationException($"Invalid basket size: {basketSize}");
        }

        // Validate treat products
        foreach (var treat in order.Treats)
        {
            ValidateTreatProducts(treat.Products);
        }

        // Calculate costs
        decimal subTotal = CalcSubtotal(order.Treats);
        decimal standardDelivery = 2.50m;
        decimal seasonalSurcharge = CalcSurcharge(order.OrderTime.Value);
        decimal totalDeliveryCost = standardDelivery + seasonalSurcharge;
        decimal orderTotalCost = subTotal + totalDeliveryCost;

        // Calculate delivery estimate
        int productCount = order.Treats.Sum(t => t.Products.Count);
        int estimatedDeliveryMinutes = CalcEstDeliveryMinutes(basketSize, productCount);

        // Assign calculated values
        order.DeliveryCost = totalDeliveryCost;
        order.OrderTotal = orderTotalCost;
        order.EstDeliveryMinutes = estimatedDeliveryMinutes;

        // Apply promotion if provided
        if (!string.IsNullOrWhiteSpace(incomingOrder.Promotion))
        {
            order.Promotion = incomingOrder.Promotion;
            ApplyPromotion(order, incomingOrder.Promotion);
        }

        _orderRepository.Add(order);
        _orderRepository.SaveChanges();

        return MapToDto(order);
    }

    public OrderDTO UpdateOrder(OrderDTO incomingOrder)
    {
        var order = _orderRepository.GetById(incomingOrder.OrderId);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order not found with id {incomingOrder.OrderId}");
        }

        // Set authoritative server time at checkout
        order.OrderTime = _dateTimeProvider.UtcNow;

        // Update treats
        var treats = new List<Treat>();
        if (incomingOrder.BasketItems != null)
        {
            foreach (var treatDto in incomingOrder.BasketItems)
            {
                var treat = new Treat();
                var productIds = treatDto.Products?.Select(p => p.ProductId).ToList() ?? new List<long>();

                var products = new List<Product>();
                foreach (var productId in productIds)
                {
                    var product = _productRepository.GetById(productId);
                    if (product == null)
                    {
                        throw new KeyNotFoundException($"Product not found with id {productId}");
                    }
                    products.Add(product);
                }

                treat.Products = products;
                treats.Add(treat);
            }
        }

        order.Treats = treats;

        // Validate basket size
        int basketSize = order.Treats.Count;
        if (!ValidateBasketSize(basketSize))
        {
            throw new InvalidOperationException($"Invalid basket size: {basketSize}");
        }

        // Validate treat products
        foreach (var treat in order.Treats)
        {
            ValidateTreatProducts(treat.Products);
        }

        // Recalculate costs
        decimal subTotal = CalcSubtotal(order.Treats);
        decimal standardDelivery = 2.50m;
        decimal seasonalSurcharge = CalcSurcharge(order.OrderTime.Value);
        decimal totalDeliveryCost = standardDelivery + seasonalSurcharge;
        decimal orderTotalCost = subTotal + totalDeliveryCost;

        // Calculate delivery estimate
        int productCount = order.Treats.Sum(t => t.Products.Count);
        int estimatedDeliveryMinutes = CalcEstDeliveryMinutes(basketSize, productCount);

        order.DeliveryCost = totalDeliveryCost;
        order.OrderTotal = orderTotalCost;
        order.EstDeliveryMinutes = estimatedDeliveryMinutes;

        // Apply promotion (if valid)
        if (!string.IsNullOrWhiteSpace(incomingOrder.Promotion))
        {
            order.Promotion = incomingOrder.Promotion;
            ApplyPromotion(order, incomingOrder.Promotion);
        }

        _orderRepository.Update(order);
        _orderRepository.SaveChanges();

        return MapToDto(order);
    }

    public CheckoutDTO CheckoutOrder(long orderId)
    {
        var order = _orderRepository.GetById(orderId);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order not found with id {orderId}");
        }

        // Set authoritative server time at checkout
        order.OrderTime = _dateTimeProvider.UtcNow;

        // Generate memorable name for the order
        if (string.IsNullOrWhiteSpace(order.MemorableName))
        {
            order.MemorableName = MemorableNameGenerator.Generate();
        }

        // Process payment through gateway
        var paymentResponse = _paymentGateway.ProcessPayment(MapToDto(order));

        if (!paymentResponse.Success)
        {
            throw new InvalidOperationException(paymentResponse.Message);
        }

        var estimatedDeliveryTime = CalcEstimatedDeliveryTime(order.OrderTime.Value, order.EstDeliveryMinutes);

        // Save the order to persist the memorable name
        _orderRepository.SaveChanges();

        return new CheckoutDTO(
            true,
            paymentResponse.TransactionId,
            MapToDto(order),
            estimatedDeliveryTime
        );
    }

    public void DeleteOrder(long orderId)
    {
        var order = _orderRepository.GetById(orderId);
        if (order == null)
        {
            throw new KeyNotFoundException($"Order not found with id {orderId}");
        }

        _orderRepository.Delete(order);
        _orderRepository.SaveChanges();
    }

    private static bool ValidateBasketSize(int basketSize)
    {
        return basketSize > 0 && basketSize <= 10;
    }

    private static void ValidateTreatProducts(List<Product> products)
    {
        if (products == null || products.Count == 0)
        {
            throw new InvalidOperationException("Treat must have at least one product");
        }

        var hasCone = products.Any(p => p.ProductType == ProductType.CONE);
        var hasFlavor = products.Any(p => p.ProductType == ProductType.FLAVOR);

        if (!hasCone || !hasFlavor)
        {
            throw new InvalidOperationException("Treat must have at least one cone and one flavor");
        }
    }

    private static decimal CalcSubtotal(List<Treat> treats)
    {
        return treats.Sum(treat => treat.Products.Sum(p => p.Price));
    }

    private static decimal CalcSurcharge(DateTime orderTime)
    {
        // Summer surcharge (June-August)
        int month = orderTime.Month;
        if (month >= 6 && month <= 8)
        {
            return 1.00m;
        }

        return 0m;
    }

    private static int CalcEstDeliveryMinutes(int basketSize, int productCount)
    {
        // Base time: 15 minutes + 2 per treat + 1 per product
        return 15 + (basketSize * 2) + productCount;
    }

    private static DateTime CalcEstimatedDeliveryTime(DateTime orderTime, int? estDeliveryMinutes)
    {
        return orderTime.AddMinutes(estDeliveryMinutes ?? 30);
    }

    private static decimal RoundMoney(decimal value)
    {
        return Math.Round(value, 2, MidpointRounding.AwayFromZero);
    }

    private void ApplyPromotion(Order order, string promotion)
    {
        if (order == null) return;

        switch (promotion)
        {
            case "LuckyForSome":
                LuckyForSome(order);
                break;
            case "MegaMelt100":
                MegaMelt100(order);
                break;
            case "Frozen40":
                Frozen40(order);
                break;
            case "TripleTreat3":
                TripleTreat3(order);
                break;
            case "ScoopThereItIs!":
                ScoopThereItIs(order);
                break;
            default:
                throw new InvalidOperationException($"Unknown promotion: {promotion}.");
        }
    }

    private void LuckyForSome(Order order)
    {
        if (order.OrderTotal <= 0) return;

        var total = order.OrderTotal;
        const decimal threshold = 13m;
        const decimal rate = 0.13m;

        if (total >= threshold)
        {
            var newTotal = RoundMoney(total - (total * rate));
            order.OrderTotal = newTotal;
        }
        else
        {
            throw new InvalidOperationException("LuckyForSome can only be applied when total cost is greater than or equal to 13.00 GBP.");
        }
    }

    private void MegaMelt100(Order order)
    {
        if (order.OrderTotal <= 0) return;

        const decimal threshold = 100m;
        const decimal discount = 20m;

        if (order.OrderTotal >= threshold)
        {
            var newTotal = RoundMoney(Math.Max(0, order.OrderTotal - discount));
            order.OrderTotal = newTotal;
        }
        else
        {
            throw new InvalidOperationException("MegaMelt100 can only be applied when total cost is greater than 100.00 GBP.");
        }
    }

    private void Frozen40(Order order)
    {
        if (order.OrderTotal <= 0) return;

        const decimal threshold = 39.99m; // 40 or greater
        const decimal factor = 0.60m; // pay 60%

        int treatCount = order.Treats?.Count ?? 0;

        if (treatCount >= 4 && order.OrderTotal >= threshold)
        {
            var newTotal = RoundMoney(order.OrderTotal * factor);
            order.OrderTotal = newTotal;
        }
        else
        {
            throw new InvalidOperationException("Frozen40 can only be applied when total cost is 40.00 GBP or more and 4 or more treats are present in basket.");
        }
    }

    private void TripleTreat3(Order order)
    {
        if (order.OrderTotal <= 0) return;

        const decimal discount = 3m;
        int treatCount = order.Treats?.Count ?? 0;

        if (treatCount >= 3)
        {
            var newTotal = RoundMoney(Math.Max(0, order.OrderTotal - discount));
            order.OrderTotal = newTotal;
        }
        else
        {
            throw new InvalidOperationException("TripleTreat3 can only be applied when 3 or more treats are present in the basket.");
        }
    }

    private void ScoopThereItIs(Order order)
    {
        if (order.OrderTotal <= 0) return;

        const decimal discount = 1m;
        var newTotal = RoundMoney(Math.Max(0, order.OrderTotal - discount));
        order.OrderTotal = newTotal;
    }

    private static OrderDTO MapToDto(Order order)
    {
        var treats = order.Treats.Select(t => new TreatDTO(
            t.Products.Select(p => new ProductDTO(
                p.Id,
                p.Name,
                p.Price,
                p.Description ?? string.Empty,
                p.Ingredients,
                p.ProductType.ToString()
            )).ToList()
        )).ToList();

        return new OrderDTO(
            order.Id,
            order.OrderTime,
            order.OrderTotal,
            order.DeliveryCost,
            order.EstDeliveryMinutes,
            order.Promotion,
            order.MemorableName,
            treats
        );
    }
}
