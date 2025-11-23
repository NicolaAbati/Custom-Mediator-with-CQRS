using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands.UpdateCustomer;

public class UpdateCustomerCommand : IRequest<bool>
{
    public UpdateCustomerCommand(Customer customer)
    {
        Customer = customer;
    }
    public Customer Customer { get; set; }
}

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, bool>
{
    private readonly ICustomersRepository _repository;
    public UpdateCustomerCommandHandler(ICustomersRepository repository)
    {
        _repository = repository;
    }

    public Task<bool> Handle(UpdateCustomerCommand request)
    {
        var result = _repository.Update(request.Customer);
        return Task.FromResult(result);
    }
}
