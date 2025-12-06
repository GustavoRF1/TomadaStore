using MongoDB.Bson;
using MongoDB.Driver;
using TomadaStore.Models.DTOs.Category;
using TomadaStore.Models.Models;
using TomadaStore.ProductAPI.Data;
using TomadaStore.ProductAPI.Repositories.Interfaces;

namespace TomadaStore.ProductAPI.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ILogger<CategoryRepository> _logger;
        private readonly IMongoCollection<Category> _categoryCollection;
        private readonly ConnectionDB _connection;

        public CategoryRepository(ILogger<CategoryRepository> logger, ConnectionDB connection)
        {
            _logger = logger;
            _connection = connection;
            _categoryCollection = _connection.GetCategoryMongoCollection();
        }

        async Task ICategoryRepository.CreateCategoryAsync(CategoryRequestDTO categoryDTO)
        {
            try
            {
                await _categoryCollection.InsertOneAsync(new Category
                (
                    categoryDTO.Id,
                    categoryDTO.Name,
                    categoryDTO.Description
                ));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating category: {ex.Message}");
                throw;
            }
        }

        async Task<CategoryResponseDTO> ICategoryRepository.GetCategoryByIdAsync(string id)
        {
            try
            {
                var category = await _categoryCollection.FindAsync(c => c.Id == ObjectId.Parse(id)).Result.FirstOrDefaultAsync();

                return new CategoryResponseDTO
                {
                    Id = category.ToString(),
                    Name = category.Name,
                    Description = category.Description
                };
            }
            catch(Exception ex)
            {
                _logger.LogError($"Error getting category: {ex.Message}");
                throw;
            }
        }
    }
}
