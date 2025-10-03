using Application.Services;
using Core.Domain.Entities;
using Core.Domain.Interfaces;
using Infrastructure.Context;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Web_API.Middleware;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("CustomerOrders"));


builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IItemRepository, ItemRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWorkRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<IErrorLogRepository, ErrorLogRepository>();
builder.Services.AddScoped<ErrorLogService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUserRepository, CurrentUserRepository>();


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (!db.Items.Any())
    {
        db.Items.AddRange(
            new Item("HPL12XO", "HP Laptop", 550m),
            new Item("HPSCR17", "HP Screen", 50m),
            new Item("HPMS45", "HP Mouse", 3.25m)
        );
        db.SaveChanges();
    }
    if (!db.Users.Any())
    {
        db.Users.Add(
            new User("admin", "admin@scopsis.com", "8C6976E5B5410415BDE908BD4DEE15DFB167A9C873FC4BB8A81F6F2AB448A918")
        );
        db.SaveChanges();
    }
    if (!db.Customers.Any())
    {
        db.Customers.Add(
            new Customer("Johnny Dagher", "j.dagher@scopsis.com", "03454544")
        );
        db.Customers.Add(
    new Customer("John Doe", "john.doe@scopsis.com", "03454544")
);
        db.Customers.Add(
    new Customer("Jane Doe","jane.doe@scopsis.com", "03454544")
);
        db.SaveChanges();
    }
}
app.UseMiddleware<ErrorLoggingMiddleware>();
app.MapControllers();


app.Run();