using CustomMediator.Api.Customers.Models;
using Microsoft.Extensions.Caching.Memory;

namespace CustomMediator.Api.Customers.Repositories;

public interface ICustomersRepository
{
    List<Customer> GetAll();
    Customer? GetById(Guid id);
    Customer Add(Customer customer);
    bool Update(Customer customer);
    bool Delete(Guid id);
}

public class CustomersRepository : ICustomersRepository
{
    private const string CacheKey = "CustomersCache";
    private readonly IMemoryCache _cache;

    public CustomersRepository(IMemoryCache cache)
    {
        _cache = cache;

        // inizializza cache se non presente
        if (!_cache.TryGetValue(CacheKey, out List<Customer> _))
        {
            var initial = new List<Customer>
            {
                new Customer { Id = Guid.NewGuid(), Name = "Uno" },
                new Customer { Id = Guid.NewGuid(), Name = "Due" }
            };
            _cache.Set(CacheKey, initial);
        }
    }

    private List<Customer> Customers => _cache.Get<List<Customer>>(CacheKey)!;

    public List<Customer> GetAll() => Customers;

    public Customer? GetById(Guid id) => Customers.FirstOrDefault(c => c.Id == id);

    public Customer Add(Customer customer)
    {
        customer.Id = Guid.NewGuid();
        Customers.Add(customer);
        _cache.Set(CacheKey, Customers);
        return customer;
    }

    public bool Update(Customer customer)
    {
        var existing = GetById(customer.Id);
        if (existing == null) return false;
        existing.Name = customer.Name;
        _cache.Set(CacheKey, Customers);
        return true;
    }

    public bool Delete(Guid id)
    {
        var customer = GetById(id);
        if (customer == null) return false;
        Customers.Remove(customer);
        _cache.Set(CacheKey, Customers);
        return true;
    }
}
