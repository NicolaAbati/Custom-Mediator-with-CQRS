using CustomMediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace CustomMediator.Api.Customers.Queries.GetCustomers;

public static class GetCustomersEndpoint
{
    public static void AddGetCustomersEndpoint(this WebApplication app)
    {
        app.MapGet("/customers", async ([FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new GetCustomersQuery());
            return Results.Ok(result);
        })
        .WithTags("Customers");
    }
}
