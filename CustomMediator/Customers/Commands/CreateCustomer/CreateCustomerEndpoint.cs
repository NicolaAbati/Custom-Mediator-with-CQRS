using CustomMediator.Api.Customers.Models;
using CustomMediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace CustomMediator.Api.Customers.Commands.AddCustomer;

public static class CreateCustomerEndpoint
{
    public static void AddCreateCustomerEndpoint(this WebApplication app)
    {
        app.MapPost("/customer", async ([FromBody] Customer customer, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new CreateCustomerCommand(customer));
            return Results.Ok(result);
        })
        .WithTags("Customers");
    }
}
