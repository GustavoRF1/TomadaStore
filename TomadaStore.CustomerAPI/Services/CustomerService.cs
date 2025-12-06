using TomadaStore.CustomerAPI.Repositories.Interfaces;
using TomadaStore.CustomerAPI.Services.Interfaces;
using TomadaStore.Models.DTOs.Customer;
using TomadaStore.Models.Models;

namespace TomadaStore.CustomerAPI.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ILogger<CustomerService> _logger;
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(
            ILogger<CustomerService> logger, 
            ICustomerRepository customerRepository
            )
        {
            _logger = logger;
            _customerRepository = customerRepository;
        }

        public Task<List<CustomerResponseDTO>> GetAllCustomersAsync()
        {
            try
            {
                return _customerRepository.GetAllCustomersAsync();
            }
            catch(Exception ex )
            {
                _logger.LogError(ex.Message);

                throw;
            }
        }

        public Task<CustomerResponseDTO> GetCustomerByIdAsync(int id)
        {
            try
            {
                return _customerRepository.GetCustomerByIdAsync(id);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.Message);

                throw;
            }
        }

        public async Task InsertCustomerAsync(CreateCustomerDTO customer)
        {
            try
            {
                var newCustomer = new Customer(customer.FirstName, customer.LastName, customer.Email);

                await _customerRepository.InsertCustomerAsync(newCustomer);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task DeleteCustomerAsync(int id)
        {
            try
            {
                await _customerRepository.DeleteCustomerAsync(id);
            }
            catch (Exception e)
            {
                _logger.LogError(e.Message);
                throw;
            }
        }
    }
}
