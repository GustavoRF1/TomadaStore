using TomadaStore.Models.DTOs._Product;
using TomadaStore.Models.DTOs.Customer;
using TomadaStore.Models.DTOs.Sale;
using TomadaStore.SaleApi.Repositories.Interfaces;
using TomadaStore.SaleApi.Services.Interfaces;

namespace TomadaStore.SaleApi.Services
{
    public class SaleService : ISaleService
    {
        private readonly ISaleRepository _saleRepository;
        
        private readonly ILogger<SaleService> _logger;
        private readonly HttpClient _httpClientProduct;
        private readonly HttpClient _httpClientCustomer;

        public SaleService(ISaleRepository saleRepository, ILogger<SaleService> logger, IHttpClientFactory httpClientFactory)
        {
            _saleRepository = saleRepository;
            _logger = logger;
            _httpClientProduct = httpClientFactory.CreateClient("productClient");
            _httpClientCustomer = httpClientFactory.CreateClient("customerClient");
        }

        public async Task CreateSaleAsync(int idCustomer, string idProduct)
        {
            try
            {
                var customer = await _httpClientCustomer.GetFromJsonAsync<CustomerResponseDTO>(idCustomer.ToString());

                var product = await _httpClientProduct.GetFromJsonAsync<ProductResponseDTO>(idProduct);

                await _saleRepository.CreateSaleAsync(customer, product);
            }
            catch(Exception ex)
            {
                _logger.LogError($"An error ocurred while creating a sale: {ex.Message}");
                throw;
            }
        }

    }
}
