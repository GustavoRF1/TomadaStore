using TomadaStore.Models.DTOs.Category;

namespace TomadaStore.ProductAPI.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<CategoryResponseDTO> GetCategoryByIdAsync(string id);
        Task CreateCategoryAsync(CategoryRequestDTO categoryDTO);
    }
}
