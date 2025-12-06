using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using TomadaStore.CustomerAPI.Services;
using TomadaStore.CustomerAPI.Services.Interfaces;
using TomadaStore.Models.DTOs.Customer;
using TomadaStore.Models.Models;

namespace TomadaStore.CustomerAPI.Controllers.v1
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ILogger<CustomerController> _logger;

        private readonly ICustomerService _customerService;

        public CustomerController(ILogger<CustomerController> logger, ICustomerService customerService)
        {
            _logger = logger;
            _customerService = customerService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateCustomerAsync([FromBody] CreateCustomerDTO customer)
        {
            try
            {
                _logger.LogInformation("Creating a new customer: ");
                await _customerService.InsertCustomerAsync(customer);

                return Created();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error ocurred while creating a new customer." + ex.Message);

                return Problem(ex.Message);
            }
        }

        [HttpGet]
        public async Task<ActionResult<List<Customer>>> GetAllCustomersAsync() 
        {
            try
            {
                var customers = await _customerService.GetAllCustomersAsync();

                return Ok(customers);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Error ocurred while retrieving all customers");

                return Problem(ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Customer>> GetCustomerByIdAsync(int id)
        {
            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(id);

                if (customer == null)
                    return NotFound();

                return Ok(customer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return Problem(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCustomerAsync(int id)
        {
            try
            {
                var customer = await _customerService.GetCustomerByIdAsync(id);

                if (customer == null)
                    return NotFound();

                await _customerService.DeleteCustomerAsync(id);
            
                return NoContent();
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.Message);

                return Problem(ex.Message);
            }
        }
    }
}
