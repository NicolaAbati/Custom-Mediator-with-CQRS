using CustomMediator.Api.Customers.Queries.GetCustomers;
using CustomMediator.Api.Customers.Queries.GetCustomer;
using CustomMediator.Api.Customers.Commands.AddCustomer;
using CustomMediator.Api.Customers.Commands.UpdateCustomer;
using CustomMediator.Api.Customers.Commands.DeleteCustomer;

namespace CustomMediator.Api.Customers.Endpoints;

public static class CustomerEndpoints
{
    public static void AddCustomersEndpoints(this WebApplication app)
    {
        app.AddGetCustomerEndpoint();
        app.AddGetCustomersEndpoint();
        app.AddCreateCustomerEndpoint();
        app.AddUpdateCustomerEndpoint();
        app.AddDeleteCustomerEndpoint();
    }
}
