using CustomMediator.Api.Customers.Models;
using CustomMediator.Api.Customers.Repositories;
using CustomMediator.Mediator;

namespace CustomMediator.Api.Customers.Queries.GetCustomers
{
    public class GetCustomersQuery : IRequest<List<Customer>> { }

    public class GetCustomersQueryHandler(ICustomersRepository repository) : IRequestHandler<GetCustomersQuery, List<Customer>>
    {
        public Task<List<Customer>> Handle(GetCustomersQuery request)
        {
            var customers = repository.GetAll();
            return Task.FromResult(customers);
        }
    }
}
