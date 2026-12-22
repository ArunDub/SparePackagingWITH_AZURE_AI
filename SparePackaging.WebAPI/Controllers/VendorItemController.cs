using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.IServices;
using System;
using System.Threading.Tasks;

namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorItemController : ControllerBase
    {
        private readonly IDataService _service;
        public VendorItemController(IDataService service)
        {
            _service = service;
        }
        [HttpGet("Get/{VendorCode}")]
        public async Task <IActionResult>Get(int VendorCode) 
        {
            if(VendorCode<=0)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Get failed", "Invalid input"));
            }
            var modelvm =await _service.VendorItemService.GetVendorItemByvendorCodeAsync(VendorCode);
            if(modelvm==null)
            {
                return NotFound(ApiResponseBuilder.GenerateNotfound("Get faild", "Data not found"));
            }            
            else
            {
                return Ok(ApiResponseBuilder.GenerateOK(modelvm, 200, "Ok", $"items-with-{VendorCode}- found"));
            }
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAll()
        {
            var modelvm = await _service.VendorItemService.GetAllAsync();

            return Ok(ApiResponseBuilder.GenerateOK(modelvm, 200, "Ok", "Vendor items found"));
        }
        [HttpGet("MyItems")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetMyItems()
        {
            var vendorIdClaim = User.FindFirst("vendorId")?.Value;

            int vendorId = Convert.ToInt32(vendorIdClaim);

            if (vendorId <= 0)
            {
                return StatusCode(403,ApiResponseBuilder.GenerateForbidden("Access Denied", "Invalid VendorId"));
            }

            var modelvm = await _service.VendorItemService.GetVendorItemByvendorCodeAsync(vendorId);

            return Ok(ApiResponseBuilder.GenerateOK( modelvm, 200, "Ok", "Vendor items found"));
        }
    }
}
