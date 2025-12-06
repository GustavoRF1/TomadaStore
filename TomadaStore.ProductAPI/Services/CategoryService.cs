using System.Linq.Expressions;
using TomadaStore.Models.DTOs.Category;
using TomadaStore.ProductAPI.Repositories.Interfaces;
using TomadaStore.ProductAPI.Services.Interfaces;

namespace TomadaStore.ProductAPI.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly Logger<CategoryService> _logger;
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(Logger<CategoryService> logger, ICategoryRepository categoryRepository)
        {
            _logger = logger;
            _categoryRepository = categoryRepository;
        }

        public async Task CreateCategoryAsync(CategoryRequestDTO categoryDTO)
        {
            try
            {
                await _categoryRepository.CreateCategoryAsync(categoryDTO);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error ocurred while creating a new category." + ex.Message);
                throw new Exception(ex.Message);
            }
        }

        async Task<CategoryResponseDTO> ICategoryService.GetCategoryByIdAsync(string id)
        {
            try
            {
                return await _categoryRepository.GetCategoryByIdAsync(id);
            }
            catch(Exception ex)
            {
                _logger.LogError("Error ocurred while getting a product." + ex.Message);
                throw new Exception(ex.Message);
            }
        }
    }
}
