using CustomMediator.Api.Customers.Models;
using CustomMediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace CustomMediator.Api.Customers.Commands.DeleteCustomer;

public static class DeleteCustomerEndpoint
{
    public static void AddDeleteCustomerEndpoint(this WebApplication app)
    {
        app.MapDelete("/customer/{id}", async (Guid id, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteCustomerCommand(id));
            return result ? Results.Ok(result) : Results.NotFound();
        })
        .WithTags("Customers");
    }
}
