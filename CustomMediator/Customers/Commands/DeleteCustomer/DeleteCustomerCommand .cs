using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommand(Guid id) : IRequest<bool>
{
    public Guid Id { get; set; } = id;
}

public class DeleteCustomerCommandHandler(ICustomersRepository repository) 
    : IRequestHandler<DeleteCustomerCommand, bool>
{
    public Task<bool> Handle(DeleteCustomerCommand request)
    {
        var result = repository.Delete(request.Id);
        return Task.FromResult(result);
    }
}
