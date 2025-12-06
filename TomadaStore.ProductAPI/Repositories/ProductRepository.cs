using MongoDB.Bson;
using MongoDB.Driver;
using System.ComponentModel;
using TomadaStore.Models.DTOs._Product;
using TomadaStore.Models.DTOs.Category;
using TomadaStore.Models.DTOs.Product;
using TomadaStore.Models.Models;
using TomadaStore.ProductAPI.Data;
using TomadaStore.ProductAPI.Repositories.Interfaces;

namespace TomadaStore.ProductAPI.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ILogger<ProductRepository> _logger;

        private readonly IMongoCollection<Product> _productCollection;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly ConnectionDB _connection;
        public ProductRepository(ILogger<ProductRepository> logger, ConnectionDB connection)
        {
            _logger = logger;
            _connection = connection;
            _productCollection = _connection.GetProductMongoCollection();
        }

        async Task IProductRepository.CreateProductAsync(ProductRequestDTO productDTO)
        {
            try
            {
                await _productCollection.InsertOneAsync(new Product
                    (
                        productDTO.Name,
                        productDTO.Description,
                        productDTO.Price,
                        new Category 
                        (
                            productDTO.Category.Id,
                            productDTO.Category.Name,
                            productDTO.Category.Description
                        )
                    ));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating product: {ex.Message}");
                throw;
            }
        }

        async Task<List<ProductResponseDTO>> IProductRepository.GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        async Task<ProductResponseDTO> IProductRepository.GetProductByIdAsync(string id)
        {
            try
            {
                var product = await _productCollection.FindAsync(p => p.Id == ObjectId.Parse(id)).Result.FirstOrDefaultAsync();

                return new ProductResponseDTO 
                { 
                    Id = product.Id, 
                    Name = product.Name, 
                    Description = product.Description, 
                    Category = new CategoryResponseDTO
                        { 
                            Id = product.Category.Id.ToString(),
                            Name = product.Category.Name, 
                            Description = product.Category.Description 
                        } 
                };

            }
            catch(Exception ex)
            {
                _logger.LogError($"Error getting product: {ex.Message}");
                throw;
            }
        }
    }
}
