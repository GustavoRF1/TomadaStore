using MongoDB.Bson;
using TomadaStore.Models.DTOs._Product;
using TomadaStore.Models.Models;
using TomadaStore.ProductAPI.Repositories.Interfaces;
using TomadaStore.ProductAPI.Services.Interfaces;

namespace TomadaStore.ProductAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly ILogger<ProductService> _logger;
        private readonly IProductRepository _productRepository;

        public ProductService(ILogger<ProductService> logger, IProductRepository productRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
        }

        public async Task CreateProductAsync(ProductRequestDTO productDTO)
        {
            try
            {
                await _productRepository.CreateProductAsync(productDTO);
            }
            catch (Exception ex)
            {
                _logger.LogError("Error occurred while creating a new product." + ex.Message);
                throw new Exception(ex.Message);
            }
        }

        Task IProductService.DeleteProductAsync(string id)
        {
            throw new NotImplementedException();
        }

        Task<List<ProductResponseDTO>> IProductService.GetAllProductsAsync()
        {
            throw new NotImplementedException();
        }

        async Task<ProductResponseDTO> IProductService.GetProductByIdAsync(string id)
        {
            try
            {
                return await _productRepository.GetProductByIdAsync(id);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error ocurred while getting a product." + ex.Message);
                throw new Exception(ex.Message);
            }
        }

        Task IProductService.UpdateProductAsync(string id, ProductRequestDTO productDTO)
        {
            throw new NotImplementedException();
        }
    }
}
