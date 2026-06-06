using ECommerce_WebAPI.Models.Supplier;
using ECommerce_WebAPI.Services;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/suppliers")]
    [ApiController]
    public class SuppliersController(ISupplierService supplierService) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierForCreatingDto request)
        {
            var result = await supplierService.CreateSupplierAsync(request);

            if (result == 0)
                return BadRequest();

            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var suppliers = await supplierService.GetAllSuppliersAsync();
            return Ok(suppliers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById([FromRoute] Guid id)
        {
            var supplier = await supplierService.GetSupplierByIdAsync(id);

            if (supplier is null)
                return NotFound();

            return Ok(supplier);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateSupplier([FromBody] SupplierForUpdatingDto request)
        {
            var result = await supplierService.UpdateSupplierAsync(request);

            if (result == 0)
                return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier([FromRoute] Guid id)
        {
            var result = await supplierService.DeleteSupplierAsync(id);

            if (result == 0)
                return NotFound();

            return Ok();
        }
    }
}
