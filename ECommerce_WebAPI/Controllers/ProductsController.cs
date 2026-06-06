using ECommerce_WebAPI.Models.Product;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Filters;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/products")]
    [ApiController]
    public class ProductsController(IProductService productService) : ControllerBase
    {
        [HttpPost]
        [SwaggerRequestExample(typeof(ProductForCreatingDto), typeof(ProductForCreatingDtoExample))]
        public async Task<IActionResult> CreateProduct([FromBody] ProductForCreatingDto request)
        {
            await productService.CreateNewProductAsync(request);
            return Created();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await productService.GetAllProductsAsync();
            return Ok(products);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetProductById([FromRoute] Guid productId)
        {
            var product = await productService.GetProductByIdAsync(productId);

            if (product is null)
                return NotFound();

            return Ok(product);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] Guid productId)
        {
            var result = await productService.DeleteProductAsync(productId);
            if (result == 0)
                return NotFound();
            return Ok();
        }


        [HttpPut]
        [SwaggerRequestExample(typeof(ProductForUpdatingDto), typeof(ProductForUpdatingDtoExample))]
        public async Task<IActionResult> UpdateProduct([FromBody] ProductForUpdatingDto request)
        {
            var result = await productService.UpdateProductAsync(request);
            if (result == 0)
                return NotFound();
            return Ok();
        }
    }
}
