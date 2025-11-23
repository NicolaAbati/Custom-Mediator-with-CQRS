using CustomMediator.Mediator;
using Microsoft.AspNetCore.Mvc;

namespace CustomMediator.Api.Customers.Queries.GetCustomer;

public static class GetCustomerEndpoint
{
    public static void AddGetCustomerEndpoint(this WebApplication app)
    {
        app.MapGet("/customer/{id}", async (Guid id, [FromServices] IMediator mediator) =>
        {
            var result = await mediator.Send(new GetCustomerQuery(id));
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithTags("Customers");
    }
}
