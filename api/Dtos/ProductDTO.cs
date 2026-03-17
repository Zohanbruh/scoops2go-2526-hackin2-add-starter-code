namespace api.Dtos;

public record ProductDTO(
    long ProductId,
    string ProductName,
    decimal Price,
    string Description,
    List<string> Ingredients,
    string Type
);
