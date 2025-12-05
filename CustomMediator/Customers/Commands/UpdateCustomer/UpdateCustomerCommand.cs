using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands.UpdateCustomer;

public class UpdateCustomerCommand(Customer customer) : IRequest<bool>
{
    public Customer Customer { get; set; } = customer;
}

public class UpdateCustomerCommandHandler(ICustomersRepository repository) : IRequestHandler<UpdateCustomerCommand, bool>
{
    public Task<bool> Handle(UpdateCustomerCommand request)
    {
        var result = repository.Update(request.Customer);
        return Task.FromResult(result);
    }
}
