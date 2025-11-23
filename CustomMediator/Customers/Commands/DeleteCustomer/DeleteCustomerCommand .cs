using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Commands.DeleteCustomer;

public class DeleteCustomerCommand : IRequest<bool>
{
    public DeleteCustomerCommand(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; set; }
}

public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, bool>
{
    private readonly ICustomersRepository _repository;
    public DeleteCustomerCommandHandler(ICustomersRepository repository)
    {
        _repository = repository;
    }

    public Task<bool> Handle(DeleteCustomerCommand request)
    {
        var result = _repository.Delete(request.Id);
        return Task.FromResult(result);
    }
}
