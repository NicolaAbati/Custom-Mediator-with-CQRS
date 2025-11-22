using CustomMediator.Api.Customers.Queries;
using CustomMediator.Api.Customers.Commands;
using CustomMediator.Mediator;
using Microsoft.AspNetCore.Mvc;
using CustomMediator.Api.Customers.Models;

namespace CustomMediator.Api.Customers.Endpoints;

public static class CustomerEndpoints
{
    public static void AddCustomersEndpoints(this WebApplication app)
    {
        app.MapGet("/customers", async ([FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new GetCustomersQuery());
            return Results.Ok(result);
        });

        app.MapGet("/customer/{id}", async (Guid id, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new GetCustomerQuery(id));
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        app.MapPost("/customer", async ([FromBody] Customer customer, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new AddCustomerCommand(customer));
            return Results.Ok(result);
        });

        app.MapPut("/customer", async ([FromBody] Customer customer, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new UpdateCustomerCommand(customer));
            return result ? Results.Ok() : Results.NotFound();
        });

        app.MapDelete("/customer/{id}", async (Guid id, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new DeleteCustomerCommand(id));
            return result ? Results.Ok(result) : Results.NotFound();
        });
    }
}
