using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Queries.GetCustomers
{
    public class GetCustomersQuery : IRequest<List<Customer>> { }

    public class GetCustomersQueryHandler : IRequestHandler<GetCustomersQuery, List<Customer>>
    {
        private readonly ICustomersRepository _repository;
        public GetCustomersQueryHandler(ICustomersRepository repository)
        {
            _repository = repository;
        }

        public Task<List<Customer>> Handle(GetCustomersQuery request)
        {
            var customers = _repository.GetAll();
            return Task.FromResult(customers);
        }
    }
}
