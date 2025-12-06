using TomadaStore.Models.DTOs._Product;

namespace TomadaStore.ProductAPI.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponseDTO>> GetAllProductsAsync();
        Task<ProductResponseDTO> GetProductByIdAsync(string id);
        Task CreateProductAsync(ProductRequestDTO productDTO);
        Task UpdateProductAsync(string id, ProductRequestDTO productDTO);
        Task DeleteProductAsync(string id);
    }
}