using ECommerce_WebAPI.Models.Category;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController(ICategoryService categoryService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryForCreatingDto request)
        {
            var result = await categoryService.CreateCategoryAsync(request);

            if (result == 0)
                return BadRequest();

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await categoryService.GetAllCategoriesAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] Guid id)
        {
            var category = await categoryService.GetCategoryByIdAsync(id);

            if (category is null)
                return NotFound();

            return Ok(category);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoryForUpdatingDto request)
        {
            var result = await categoryService.UpdateCategoryAsync(request);

            if (result == 0)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        {
            var result = await categoryService.DeleteCategoryAsync(id);

            if (result == 0)
                return NotFound();

            return Ok();
        }
    }
}
