using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands.AddCustomer;

public class CreateCustomerCommand(Customer customer) : IRequest<Guid>
{
    public Customer Customer { get; set; } = customer;
}

public class AddCustomerCommandHandler(ICustomersRepository repository) 
    : IRequestHandler<CreateCustomerCommand, Guid>
{
    public Task<Guid> Handle(CreateCustomerCommand request)
    {
        var customers = repository.Add(request.Customer);
        return Task.FromResult(customers.Id);
    }
}
