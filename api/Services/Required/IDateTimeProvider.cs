namespace api.Services.Required;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
}