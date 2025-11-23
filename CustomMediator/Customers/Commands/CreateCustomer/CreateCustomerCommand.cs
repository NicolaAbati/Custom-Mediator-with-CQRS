using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands.AddCustomer;

public class CreateCustomerCommand : IRequest<Guid>
{
    public CreateCustomerCommand(Customer customer)
    {
        Customer = customer;
    }

    public Customer Customer { get; set; }
}

public class AddCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly ICustomersRepository _repository;
    public AddCustomerCommandHandler(ICustomersRepository repository)
    {
        _repository = repository;
    }

    public Task<Guid> Handle(CreateCustomerCommand request)
    {
        var customers = _repository.Add(request.Customer);
        return Task.FromResult(customers.Id);
    }
}
