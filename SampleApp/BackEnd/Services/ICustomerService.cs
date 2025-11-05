using BackEnd.Models;

namespace BackEnd.Services;

/// <summary>
/// Defines the contract for customer-related operations.
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Retrieves all customers from the data store.
    /// </summary>
    /// <returns>A collection of all customers.</returns>
    Task<IEnumerable<Customer>> GetAllCustomersAsync();

    /// <summary>
    /// Retrieves a specific customer by their unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <returns>The customer if found; otherwise, null.</returns>
    Task<Customer?> GetCustomerByIdAsync(int id);

    /// <summary>
    /// Creates a new customer in the data store.
    /// </summary>
    /// <param name="customer">The customer to create.</param>
    /// <returns>The created customer with assigned ID.</returns>
    /// <exception cref="ArgumentNullException">Thrown when customer is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown when a customer with the same email already exists.</exception>
    Task<Customer> CreateCustomerAsync(Customer customer);

    /// <summary>
    /// Updates an existing customer in the data store.
    /// </summary>
    /// <param name="id">The unique identifier of the customer to update.</param>
    /// <param name="customer">The updated customer data.</param>
    /// <returns>The updated customer if found; otherwise, null.</returns>
    /// <exception cref="ArgumentNullException">Thrown when customer is null.</exception>
    Task<Customer?> UpdateCustomerAsync(int id, Customer customer);

    /// <summary>
    /// Deletes a customer from the data store.
    /// </summary>
    /// <param name="id">The unique identifier of the customer to delete.</param>
    /// <returns>True if the customer was deleted; otherwise, false.</returns>
    Task<bool> DeleteCustomerAsync(int id);
}
