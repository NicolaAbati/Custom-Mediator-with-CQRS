using CustomMediator.Api.Customers.Endpoints;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

builder.Services.AddMediator();
builder.Services.AddScoped<ICustomersRepository, CustomersRepository>();

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

builder.WebHost.UseUrls("http://0.0.0.0:7121");
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseResponseCompression();

app.AddCustomersEndpoints();

app.Run();
