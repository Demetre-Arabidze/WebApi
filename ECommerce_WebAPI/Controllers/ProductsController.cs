using ECommerce_WebAPI.Models.Product;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;
using System.Net;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [SwaggerRequestExample(typeof(ProductForCreatingDto), typeof(ProductForCreatingDtoExample))]
        public async Task<IActionResult> CreateProduct([FromBody] ProductForCreatingDto request)
        {
            var result = await productService.CreateNewProductAsync(request);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.Created));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await productService.GetAllProductsAsync();
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductById([FromRoute] Guid productId)
        {
            var result = await productService.GetProductByIdAsync(productId);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpDelete("{productId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct([FromRoute] Guid productId)
        {
            var result = await productService.DeleteProductAsync(productId);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.NoContent));

            return StatusCode(response.HttpStatusCode, response);
        }


        [HttpPut]
        [Authorize(Roles = "Admin")]
        [SwaggerRequestExample(typeof(ProductForUpdatingDto), typeof(ProductForUpdatingDtoExample))]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductForUpdatingDto request)
        {
            var result = await productService.UpdateProductAsync(request);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);

        }
    }
}
