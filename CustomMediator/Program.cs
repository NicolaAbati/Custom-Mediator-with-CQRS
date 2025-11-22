using CustomMediator.Api.Customers.Endpoints;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

// -------------------------------------------------------------------------------------------

//builder.Services.AddTransient<IRequestHandler<GetCustomersQuery, List<string>>, GetCustomersQueryHandler>();

var assembly = Assembly.GetExecutingAssembly();
var handlerTypes = assembly.GetTypes()
    .Where(t => t.GetInterfaces()
                 .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)));

foreach (var type in handlerTypes)
{
    foreach (var iface in type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>)))
    {
        builder.Services.AddScoped(iface, type);
    }
}

builder.Services.AddScoped<IMediator, Mediator>();

// -------------------------------------------------------------------------------------------

builder.Services.AddScoped<ICustomersRepository, CustomersRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.AddCustomersEndpoints();


app.Run();
