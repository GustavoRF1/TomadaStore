using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TomadaStore.Models.DTOs.Category;
using TomadaStore.ProductAPI.Services.Interfaces;

namespace TomadaStore.ProductAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ILogger<CategoryController> _logger;
        private readonly ICategoryService _categoryService;

        public CategoryController(ILogger<CategoryController> logger, ICategoryService categoryService)
        {
            _logger = logger;
            _categoryService = categoryService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryResponseDTO>> GetCategoryByIdAsync(string id)
        {
            try
            {
                var category = await _categoryService.GetCategoryByIdAsync(id);

                return Ok(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error ocurred while getting category.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult> CreateCategoryAsync([FromBody] CategoryRequestDTO category)
        {
            try
            {
                await _categoryService.CreateCategoryAsync(category);

                return Created();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error ocurred while creating category.");
                return StatusCode(StatusCodes.Status500InternalServerError, "Internal server error");
            }
        }
    }
}
