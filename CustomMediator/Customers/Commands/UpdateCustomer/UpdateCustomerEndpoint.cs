using CustomMediator.Api.Customers.Models;
using CustomMediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace CustomMediator.Api.Customers.Commands.UpdateCustomer;

public static class UpdateCustomerEndpoint
{
    public static void AddUpdateCustomerEndpoint(this WebApplication app)
    {
        app.MapPut("/customer", async ([FromBody] Customer customer, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new UpdateCustomerCommand(customer));
            return result ? Results.Ok() : Results.NotFound();
        })
        .WithTags("Customers");
    }
}
