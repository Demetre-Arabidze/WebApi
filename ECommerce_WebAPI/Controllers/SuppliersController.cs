using ECommerce_WebAPI.Models.Supplier;
using ECommerce_WebAPI.Services;
using ECommerce_WebAPI.Services.Cotracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ECommerce_WebAPI.Controllers
{
    [Route("api/suppliers")]
    [ApiController]
    public class SuppliersController(ISupplierService supplierService) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> CreateSupplier([FromBody] SupplierForCreatingDto request)
        {
            var result = await supplierService.CreateSupplierAsync(request);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSuppliers()
        {
            var result = await supplierService.GetAllSuppliersAsync();
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById([FromRoute] Guid id)
        {
            var result = await supplierService.GetSupplierByIdAsync(id);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpPut]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> UpdateSupplier([FromBody] SupplierForUpdatingDto request)
        {
            var result = await supplierService.UpdateSupplierAsync(request);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Supplier")]
        public async Task<IActionResult> DeleteSupplier([FromRoute] Guid id)
        {
            var result = await supplierService.DeleteSupplierAsync(id);
            var response = new CommonResponse(CommonResponseMessage.SuccessMessage, result, true, Convert.ToInt32(HttpStatusCode.OK));

            return StatusCode(response.HttpStatusCode, response);
        }
    }
}
