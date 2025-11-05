using BackEnd.Models;
using BackEnd.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BackEnd.Tests.Services;

/// <summary>
/// Unit tests for the CustomerService class.
/// Tests CRUD operations and error handling scenarios.
/// </summary>
public class CustomerServiceTests
{
    private readonly Mock<ILogger<CustomerService>> _mockLogger;
    private readonly CustomerService _customerService;

    public CustomerServiceTests()
    {
        _mockLogger = new Mock<ILogger<CustomerService>>();
        _customerService = new CustomerService(_mockLogger.Object);
    }

    [Fact]
    public async Task GetAllCustomersAsync_ShouldReturnSeededCustomers()
    {
        // Act
        var customers = await _customerService.GetAllCustomersAsync();

        // Assert
        Assert.NotNull(customers);
        Assert.NotEmpty(customers);
        Assert.Equal(3, customers.Count()); // Three seeded customers
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithValidId_ShouldReturnCustomer()
    {
        // Arrange
        var allCustomers = await _customerService.GetAllCustomersAsync();
        var firstCustomer = allCustomers.First();

        // Act
        var result = await _customerService.GetCustomerByIdAsync(firstCustomer.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(firstCustomer.Id, result.Id);
        Assert.Equal(firstCustomer.Email, result.Email);
    }

    [Fact]
    public async Task GetCustomerByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        int invalidId = 99999;

        // Act
        var result = await _customerService.GetCustomerByIdAsync(invalidId);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateCustomerAsync_WithValidData_ShouldCreateCustomer()
    {
        // Arrange
        var newCustomer = new Customer
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test.user@example.com",
            PhoneNumber = "555-9999"
        };

        // Act
        var result = await _customerService.CreateCustomerAsync(newCustomer);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.Id > 0);
        Assert.Equal(newCustomer.FirstName, result.FirstName);
        Assert.Equal(newCustomer.LastName, result.LastName);
        Assert.Equal(newCustomer.Email, result.Email);
        Assert.NotEqual(DateTime.MinValue, result.CreatedAt);
    }

    [Fact]
    public async Task CreateCustomerAsync_WithNullCustomer_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => 
            _customerService.CreateCustomerAsync(null!));
    }

    [Fact]
    public async Task CreateCustomerAsync_WithDuplicateEmail_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var existingCustomers = await _customerService.GetAllCustomersAsync();
        var existingEmail = existingCustomers.First().Email;

        var duplicateCustomer = new Customer
        {
            FirstName = "Duplicate",
            LastName = "User",
            Email = existingEmail,
            PhoneNumber = "555-8888"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _customerService.CreateCustomerAsync(duplicateCustomer));
        
        Assert.Contains(existingEmail, exception.Message);
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithValidData_ShouldUpdateCustomer()
    {
        // Arrange
        var allCustomers = await _customerService.GetAllCustomersAsync();
        var customerToUpdate = allCustomers.First();
        var originalCreatedAt = customerToUpdate.CreatedAt;

        var updatedData = new Customer
        {
            FirstName = "Updated",
            LastName = "Name",
            Email = "updated.email@example.com",
            PhoneNumber = "555-7777"
        };

        // Act
        var result = await _customerService.UpdateCustomerAsync(customerToUpdate.Id, updatedData);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(customerToUpdate.Id, result.Id);
        Assert.Equal(updatedData.FirstName, result.FirstName);
        Assert.Equal(updatedData.LastName, result.LastName);
        Assert.Equal(updatedData.Email, result.Email);
        Assert.Equal(originalCreatedAt, result.CreatedAt); // CreatedAt should not change
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        int invalidId = 99999;
        var updateData = new Customer
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@example.com"
        };

        // Act
        var result = await _customerService.UpdateCustomerAsync(invalidId, updateData);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithNullCustomer_ShouldThrowArgumentNullException()
    {
        // Arrange
        int validId = 1;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => 
            _customerService.UpdateCustomerAsync(validId, null!));
    }

    [Fact]
    public async Task UpdateCustomerAsync_WithDuplicateEmail_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var allCustomers = await _customerService.GetAllCustomersAsync();
        var firstCustomer = allCustomers.First();
        var secondCustomer = allCustomers.Skip(1).First();

        var updateData = new Customer
        {
            FirstName = firstCustomer.FirstName,
            LastName = firstCustomer.LastName,
            Email = secondCustomer.Email, // Using email from another customer
            PhoneNumber = firstCustomer.PhoneNumber
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => 
            _customerService.UpdateCustomerAsync(firstCustomer.Id, updateData));
        
        Assert.Contains(secondCustomer.Email, exception.Message);
    }

    [Fact]
    public async Task DeleteCustomerAsync_WithValidId_ShouldReturnTrue()
    {
        // Arrange
        var newCustomer = new Customer
        {
            FirstName = "ToDelete",
            LastName = "User",
            Email = "todelete@example.com"
        };
        var created = await _customerService.CreateCustomerAsync(newCustomer);

        // Act
        var result = await _customerService.DeleteCustomerAsync(created.Id);

        // Assert
        Assert.True(result);

        // Verify customer is actually deleted
        var deletedCustomer = await _customerService.GetCustomerByIdAsync(created.Id);
        Assert.Null(deletedCustomer);
    }

    [Fact]
    public async Task DeleteCustomerAsync_WithInvalidId_ShouldReturnFalse()
    {
        // Arrange
        int invalidId = 99999;

        // Act
        var result = await _customerService.DeleteCustomerAsync(invalidId);

        // Assert
        Assert.False(result);
    }
}
