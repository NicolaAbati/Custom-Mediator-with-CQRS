using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Queries.GetCustomer;

public class GetCustomerQuery : IRequest<Customer>
{
    public GetCustomerQuery(Guid requestId)
    {
        Id = requestId;
    }

    public Guid Id { get; set; }
}

public class GetCustomerQueryHandler : IRequestHandler<GetCustomerQuery, Customer>
{
    private readonly ICustomersRepository _repository;
    public GetCustomerQueryHandler(ICustomersRepository repository)
    {
        _repository = repository;
    }

    public Task<Customer> Handle(GetCustomerQuery request)
    {
        var customers = _repository.GetById(request.Id);
        return Task.FromResult(customers);
    }
}
