using TomadaStore.Models.DTOs.Category;

namespace TomadaStore.ProductAPI.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task CreateCategoryAsync(CategoryRequestDTO categoryDTO);
        Task<CategoryResponseDTO> GetCategoryByIdAsync(string id);
    }
}