using api.Services.Required;

namespace api.Infrastructure.SystemDateTimeProvider;

public class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}