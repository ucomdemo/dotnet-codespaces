using BackEnd.Controllers;
using BackEnd.Models;
using BackEnd.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace BackEnd.Tests.Controllers;

/// <summary>
/// Unit tests for the CustomersController class.
/// Tests API endpoints and error handling.
/// </summary>
public class CustomersControllerTests
{
    private readonly Mock<ICustomerService> _mockCustomerService;
    private readonly Mock<ILogger<CustomersController>> _mockLogger;
    private readonly CustomersController _controller;

    public CustomersControllerTests()
    {
        _mockCustomerService = new Mock<ICustomerService>();
        _mockLogger = new Mock<ILogger<CustomersController>>();
        _controller = new CustomersController(_mockCustomerService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllCustomers_ShouldReturnOkWithCustomers()
    {
        // Arrange
        var customers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com" },
            new Customer { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com" }
        };
        _mockCustomerService.Setup(s => s.GetAllCustomersAsync()).ReturnsAsync(customers);

        // Act
        var result = await _controller.GetAllCustomers();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedCustomers = Assert.IsAssignableFrom<IEnumerable<Customer>>(okResult.Value);
        Assert.Equal(2, returnedCustomers.Count());
    }

    [Fact]
    public async Task GetCustomerById_WithValidId_ShouldReturnOkWithCustomer()
    {
        // Arrange
        var customer = new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com" };
        _mockCustomerService.Setup(s => s.GetCustomerByIdAsync(1)).ReturnsAsync(customer);

        // Act
        var result = await _controller.GetCustomerById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedCustomer = Assert.IsType<Customer>(okResult.Value);
        Assert.Equal(1, returnedCustomer.Id);
    }

    [Fact]
    public async Task GetCustomerById_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        _mockCustomerService.Setup(s => s.GetCustomerByIdAsync(999)).ReturnsAsync((Customer?)null);

        // Act
        var result = await _controller.GetCustomerById(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task CreateCustomer_WithValidData_ShouldReturnCreated()
    {
        // Arrange
        var newCustomer = new Customer { FirstName = "Test", LastName = "User", Email = "test@example.com" };
        var createdCustomer = new Customer { Id = 1, FirstName = "Test", LastName = "User", Email = "test@example.com" };
        _mockCustomerService.Setup(s => s.CreateCustomerAsync(It.IsAny<Customer>())).ReturnsAsync(createdCustomer);

        // Act
        var result = await _controller.CreateCustomer(newCustomer);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedCustomer = Assert.IsType<Customer>(createdResult.Value);
        Assert.Equal(1, returnedCustomer.Id);
        Assert.Equal("test@example.com", returnedCustomer.Email);
    }

    [Fact]
    public async Task CreateCustomer_WithDuplicateEmail_ShouldReturnConflict()
    {
        // Arrange
        var newCustomer = new Customer { FirstName = "Test", LastName = "User", Email = "existing@example.com" };
        _mockCustomerService.Setup(s => s.CreateCustomerAsync(It.IsAny<Customer>()))
            .ThrowsAsync(new InvalidOperationException("A customer with email 'existing@example.com' already exists."));

        // Act
        var result = await _controller.CreateCustomer(newCustomer);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.NotNull(conflictResult.Value);
    }

    [Fact]
    public async Task CreateCustomer_WithUnexpectedError_ShouldReturn500()
    {
        // Arrange
        var newCustomer = new Customer { FirstName = "Test", LastName = "User", Email = "test@example.com" };
        _mockCustomerService.Setup(s => s.CreateCustomerAsync(It.IsAny<Customer>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        // Act
        var result = await _controller.CreateCustomer(newCustomer);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_WithValidData_ShouldReturnOk()
    {
        // Arrange
        var updateData = new Customer { FirstName = "Updated", LastName = "User", Email = "updated@example.com" };
        var updatedCustomer = new Customer { Id = 1, FirstName = "Updated", LastName = "User", Email = "updated@example.com" };
        _mockCustomerService.Setup(s => s.UpdateCustomerAsync(1, It.IsAny<Customer>())).ReturnsAsync(updatedCustomer);

        // Act
        var result = await _controller.UpdateCustomer(1, updateData);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedCustomer = Assert.IsType<Customer>(okResult.Value);
        Assert.Equal("Updated", returnedCustomer.FirstName);
    }

    [Fact]
    public async Task UpdateCustomer_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        var updateData = new Customer { FirstName = "Updated", LastName = "User", Email = "updated@example.com" };
        _mockCustomerService.Setup(s => s.UpdateCustomerAsync(999, It.IsAny<Customer>())).ReturnsAsync((Customer?)null);

        // Act
        var result = await _controller.UpdateCustomer(999, updateData);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result.Result);
    }

    [Fact]
    public async Task UpdateCustomer_WithDuplicateEmail_ShouldReturnConflict()
    {
        // Arrange
        var updateData = new Customer { FirstName = "Updated", LastName = "User", Email = "duplicate@example.com" };
        _mockCustomerService.Setup(s => s.UpdateCustomerAsync(1, It.IsAny<Customer>()))
            .ThrowsAsync(new InvalidOperationException("A customer with email 'duplicate@example.com' already exists."));

        // Act
        var result = await _controller.UpdateCustomer(1, updateData);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);
        Assert.NotNull(conflictResult.Value);
    }

    [Fact]
    public async Task UpdateCustomer_WithUnexpectedError_ShouldReturn500()
    {
        // Arrange
        var updateData = new Customer { FirstName = "Updated", LastName = "User", Email = "updated@example.com" };
        _mockCustomerService.Setup(s => s.UpdateCustomerAsync(1, It.IsAny<Customer>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        // Act
        var result = await _controller.UpdateCustomer(1, updateData);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result.Result);
        Assert.Equal(500, statusResult.StatusCode);
    }

    [Fact]
    public async Task DeleteCustomer_WithValidId_ShouldReturnNoContent()
    {
        // Arrange
        _mockCustomerService.Setup(s => s.DeleteCustomerAsync(1)).ReturnsAsync(true);

        // Act
        var result = await _controller.DeleteCustomer(1);

        // Assert
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task DeleteCustomer_WithInvalidId_ShouldReturnNotFound()
    {
        // Arrange
        _mockCustomerService.Setup(s => s.DeleteCustomerAsync(999)).ReturnsAsync(false);

        // Act
        var result = await _controller.DeleteCustomer(999);

        // Assert
        Assert.IsType<NotFoundObjectResult>(result);
    }

    [Fact]
    public async Task DeleteCustomer_WithUnexpectedError_ShouldReturn500()
    {
        // Arrange
        _mockCustomerService.Setup(s => s.DeleteCustomerAsync(1))
            .ThrowsAsync(new Exception("Unexpected error"));

        // Act
        var result = await _controller.DeleteCustomer(1);

        // Assert
        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(500, statusResult.StatusCode);
    }
}
