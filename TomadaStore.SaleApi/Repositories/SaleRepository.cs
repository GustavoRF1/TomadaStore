using MongoDB.Driver;
using TomadaStore.Models.DTOs._Product;
using TomadaStore.Models.DTOs.Customer;
using TomadaStore.Models.DTOs.Sale;
using TomadaStore.Models.Models;
using TomadaStore.SaleApi.Data;
using TomadaStore.SaleApi.Repositories.Interfaces;

namespace TomadaStore.SaleApi.Repositories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly ILogger<SaleRepository> _logger;

        private readonly IMongoCollection<Sale> _mongoCollection;
        private readonly ConnectionDB _connection;
        public SaleRepository(ILogger<SaleRepository> logger, ConnectionDB connection)
        {
            _logger = logger;
            _connection = connection;
            _mongoCollection = _connection.GetMongoCollection();
        }

        public async Task CreateSaleAsync(CustomerResponseDTO customerDTO, ProductResponseDTO productDTO)
        {
            try
            {
                var products = new List<Product>();
                var category = new Category
                (
                    productDTO.Category.Id,
                    productDTO.Category.Name,
                    productDTO.Category.Description
                );

                var product = new Product
                (
                    productDTO.Id,
                    productDTO.Name,
                    productDTO.Description,
                    productDTO.Price,
                    category
                );

                products.Add(product);

                var customer = new Customer
                (
                    customerDTO.Id,
                    customerDTO.FirstName,
                    customerDTO.LastName,
                    customerDTO.Email,
                    customerDTO.PhoneNumber,
                    customerDTO.Active
                );

                await _mongoCollection.InsertOneAsync(new Sale
                (
                    customer,
                    products,
                    productDTO.Price
                ));
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error creating sale: {ex.Message}");
                throw;
            }
        }
    }
}
