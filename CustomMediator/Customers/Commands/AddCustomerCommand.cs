using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands;

public class AddCustomerCommand : IRequest<Guid>
{
    public AddCustomerCommand(Customer customer)
    {
        Customer = customer;
    }

    public Customer Customer { get; set; }
}

public class AddCustomerCommandHandler : IRequestHandler<AddCustomerCommand, Guid>
{
    private readonly ICustomersRepository _repository;
    public AddCustomerCommandHandler(ICustomersRepository repository)
    {
        _repository = repository;
    }

    public Task<Guid> Handle(AddCustomerCommand request)
    {
        var customers = _repository.Add(request.Customer);
        return Task.FromResult(customers.Id);
    }
}
