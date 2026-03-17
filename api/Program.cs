using api.Infrastructure.EntityFramework;
using api.Infrastructure.SuccessfulPaymentService;
using api.Infrastructure.SystemDateTimeProvider;
using api.Infrastructure.JwtAuth;
using api.Services;
using api.Services.Provided;
using api.Services.Required;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=scoops2go.db"));

// Register repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Register infrastructure services
builder.Services.AddScoped<IPaymentGateway, SuccessfulPaymentService>();
builder.Services.AddScoped<IDateTimeProvider, SystemDateTimeProvider>();
builder.Services.AddHttpClient("AuthServer", client =>
{
    var authority = builder.Configuration["Auth:Authority"] ?? "http://localhost:5001";
    if (!authority.EndsWith("/")) authority += "/";
    client.BaseAddress = new Uri(authority);
});
builder.Services.AddScoped<IAuthenticationService, JwtAuthenticationService>();

// Register business services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IUserService, UserService>();


// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowViteApp", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers();

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated(); // Create database and tables if they don't exist
    SeedData.Initialize(context);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowViteApp");

app.UseMiddleware<JwtAuthMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
