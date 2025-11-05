using BackEnd.Models;
using System.Collections.Concurrent;

namespace BackEnd.Services;

/// <summary>
/// Provides in-memory implementation of customer management operations.
/// </summary>
public class CustomerService : ICustomerService
{
    private readonly ConcurrentDictionary<int, Customer> _customers = new();
    private int _nextId = 1;
    private readonly ILogger<CustomerService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomerService"/> class.
    /// </summary>
    /// <param name="logger">The logger instance.</param>
    public CustomerService(ILogger<CustomerService> logger)
    {
        _logger = logger;
        SeedData();
    }

    /// <summary>
    /// Seeds initial customer data for testing purposes.
    /// </summary>
    private void SeedData()
    {
        var customers = new[]
        {
            new Customer
            {
                Id = _nextId++,
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                PhoneNumber = "555-0100",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new Customer
            {
                Id = _nextId++,
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                PhoneNumber = "555-0101",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new Customer
            {
                Id = _nextId++,
                FirstName = "Bob",
                LastName = "Johnson",
                Email = "bob.johnson@example.com",
                PhoneNumber = "555-0102",
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            }
        };

        foreach (var customer in customers)
        {
            _customers.TryAdd(customer.Id, customer);
        }
    }

    /// <inheritdoc/>
    public Task<IEnumerable<Customer>> GetAllCustomersAsync()
    {
        _logger.LogInformation("Retrieving all customers. Count: {Count}", _customers.Count);
        return Task.FromResult(_customers.Values.AsEnumerable());
    }

    /// <inheritdoc/>
    public Task<Customer?> GetCustomerByIdAsync(int id)
    {
        _logger.LogInformation("Retrieving customer with ID: {Id}", id);
        _customers.TryGetValue(id, out var customer);
        
        if (customer == null)
        {
            _logger.LogWarning("Customer with ID {Id} not found", id);
        }
        
        return Task.FromResult(customer);
    }

    /// <inheritdoc/>
    public Task<Customer> CreateCustomerAsync(Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        // Check if email already exists
        if (_customers.Values.Any(c => c.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase)))
        {
            _logger.LogError("Customer with email {Email} already exists", customer.Email);
            throw new InvalidOperationException($"A customer with email '{customer.Email}' already exists.");
        }

        customer.Id = _nextId++;
        customer.CreatedAt = DateTime.UtcNow;

        if (!_customers.TryAdd(customer.Id, customer))
        {
            _logger.LogError("Failed to add customer with ID {Id}", customer.Id);
            throw new InvalidOperationException("Failed to create customer.");
        }

        _logger.LogInformation("Created customer with ID: {Id}", customer.Id);
        return Task.FromResult(customer);
    }

    /// <inheritdoc/>
    public Task<Customer?> UpdateCustomerAsync(int id, Customer customer)
    {
        ArgumentNullException.ThrowIfNull(customer);

        if (!_customers.TryGetValue(id, out var existingCustomer))
        {
            _logger.LogWarning("Cannot update: Customer with ID {Id} not found", id);
            return Task.FromResult<Customer?>(null);
        }

        // Check if email is being changed to one that already exists
        if (!existingCustomer.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase) &&
            _customers.Values.Any(c => c.Id != id && c.Email.Equals(customer.Email, StringComparison.OrdinalIgnoreCase)))
        {
            _logger.LogError("Cannot update: Customer with email {Email} already exists", customer.Email);
            throw new InvalidOperationException($"A customer with email '{customer.Email}' already exists.");
        }

        customer.Id = id;
        customer.CreatedAt = existingCustomer.CreatedAt;
        _customers[id] = customer;

        _logger.LogInformation("Updated customer with ID: {Id}", id);
        return Task.FromResult<Customer?>(customer);
    }

    /// <inheritdoc/>
    public Task<bool> DeleteCustomerAsync(int id)
    {
        var result = _customers.TryRemove(id, out _);
        
        if (result)
        {
            _logger.LogInformation("Deleted customer with ID: {Id}", id);
        }
        else
        {
            _logger.LogWarning("Cannot delete: Customer with ID {Id} not found", id);
        }
        
        return Task.FromResult(result);
    }
}
