using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Queries.GetCustomer;

public class GetCustomerQuery(Guid requestId) : IRequest<Customer>
{
    public Guid Id { get; set; } = requestId;
}

public class GetCustomerQueryHandler(ICustomersRepository repository) : IRequestHandler<GetCustomerQuery, Customer>
{
    public Task<Customer?> Handle(GetCustomerQuery request)
    {
        var customers = repository.GetById(request.Id);
        return Task.FromResult(customers);
    }
}
