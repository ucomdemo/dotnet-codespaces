using BackEnd.Models;
using BackEnd.Services;
using Microsoft.AspNetCore.Mvc;

namespace BackEnd.Controllers;

/// <summary>
/// API controller for managing customer data.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;
    private readonly ILogger<CustomersController> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="CustomersController"/> class.
    /// </summary>
    /// <param name="customerService">The customer service.</param>
    /// <param name="logger">The logger instance.</param>
    public CustomersController(ICustomerService customerService, ILogger<CustomersController> logger)
    {
        _customerService = customerService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all customers.
    /// </summary>
    /// <returns>A collection of all customers.</returns>
    /// <response code="200">Returns the list of customers.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Customer>>> GetAllCustomers()
    {
        _logger.LogInformation("GET api/customers - Retrieving all customers");
        var customers = await _customerService.GetAllCustomersAsync();
        return Ok(customers);
    }

    /// <summary>
    /// Retrieves a specific customer by ID.
    /// </summary>
    /// <param name="id">The unique identifier of the customer.</param>
    /// <returns>The customer if found.</returns>
    /// <response code="200">Returns the requested customer.</response>
    /// <response code="404">If the customer is not found.</response>
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Customer>> GetCustomerById(int id)
    {
        _logger.LogInformation("GET api/customers/{Id} - Retrieving customer", id);
        
        var customer = await _customerService.GetCustomerByIdAsync(id);
        
        if (customer == null)
        {
            _logger.LogWarning("Customer with ID {Id} not found", id);
            return NotFound(new { message = $"Customer with ID {id} not found." });
        }

        return Ok(customer);
    }

    /// <summary>
    /// Creates a new customer.
    /// </summary>
    /// <param name="customer">The customer to create.</param>
    /// <returns>The created customer.</returns>
    /// <response code="201">Returns the newly created customer.</response>
    /// <response code="400">If the customer data is invalid.</response>
    /// <response code="409">If a customer with the same email already exists.</response>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Customer>> CreateCustomer([FromBody] Customer customer)
    {
        _logger.LogInformation("POST api/customers - Creating new customer");

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var createdCustomer = await _customerService.CreateCustomerAsync(customer);
            _logger.LogInformation("Customer created with ID: {Id}", createdCustomer.Id);
            
            return CreatedAtAction(
                nameof(GetCustomerById),
                new { id = createdCustomer.Id },
                createdCustomer);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error creating customer: {Message}", ex.Message);
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error creating customer");
            return StatusCode(500, new { message = "An error occurred while creating the customer." });
        }
    }

    /// <summary>
    /// Updates an existing customer.
    /// </summary>
    /// <param name="id">The unique identifier of the customer to update.</param>
    /// <param name="customer">The updated customer data.</param>
    /// <returns>The updated customer.</returns>
    /// <response code="200">Returns the updated customer.</response>
    /// <response code="400">If the customer data is invalid or IDs don't match.</response>
    /// <response code="404">If the customer is not found.</response>
    /// <response code="409">If a customer with the same email already exists.</response>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Customer>> UpdateCustomer(int id, [FromBody] Customer customer)
    {
        _logger.LogInformation("PUT api/customers/{Id} - Updating customer", id);

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var updatedCustomer = await _customerService.UpdateCustomerAsync(id, customer);
            
            if (updatedCustomer == null)
            {
                _logger.LogWarning("Customer with ID {Id} not found for update", id);
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            _logger.LogInformation("Customer with ID {Id} updated successfully", id);
            return Ok(updatedCustomer);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogError(ex, "Error updating customer: {Message}", ex.Message);
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error updating customer with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while updating the customer." });
        }
    }

    /// <summary>
    /// Deletes a customer.
    /// </summary>
    /// <param name="id">The unique identifier of the customer to delete.</param>
    /// <returns>No content if successful.</returns>
    /// <response code="204">If the customer was successfully deleted.</response>
    /// <response code="404">If the customer is not found.</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCustomer(int id)
    {
        _logger.LogInformation("DELETE api/customers/{Id} - Deleting customer", id);

        try
        {
            var result = await _customerService.DeleteCustomerAsync(id);
            
            if (!result)
            {
                _logger.LogWarning("Customer with ID {Id} not found for deletion", id);
                return NotFound(new { message = $"Customer with ID {id} not found." });
            }

            _logger.LogInformation("Customer with ID {Id} deleted successfully", id);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error deleting customer with ID {Id}", id);
            return StatusCode(500, new { message = "An error occurred while deleting the customer." });
        }
    }
}
