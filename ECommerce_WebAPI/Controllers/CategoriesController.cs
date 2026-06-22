using ECommerce_WebAPI.Entities;
using ECommerce_WebAPI.Models.Category;
using ECommerce_WebAPI.Models.Common;
using ECommerce_WebAPI.Services;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;
using System.Net;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/categories")]
    [ApiController]
    public class CategoriesController(
        ICategoryService categoryService,
        IProductService productService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryForCreatingDto request)
        {
            var result = await categoryService.CreateCategoryAsync(request);

            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.Created));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var result = await categoryService.GetAllCategoriesAsync();
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] Guid id)
        {
            var result = await categoryService.GetCategoryByIdAsync(id);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet("{categoryId}/products")]
        public async Task<IActionResult> GetCategoryProducts([FromRoute] Guid categoryId, [FromQuery] PagedRequestDto parameters)
        {
            var result = await productService.GetProductsByCategoryId(categoryId, parameters);

            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }



        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateCategory([FromBody] CategoryForUpdatingDto request)
        {
            var result = await categoryService.UpdateCategoryAsync(request);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        [SwaggerRequestExample(typeof(CategoryForUpdatingDto), typeof(CategoryForUpdatingDtoExample))]
        public async Task<IActionResult> DeleteCategory([FromRoute] Guid id)
        {
            var result = await categoryService.DeleteCategoryAsync(id);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }
    }
}
