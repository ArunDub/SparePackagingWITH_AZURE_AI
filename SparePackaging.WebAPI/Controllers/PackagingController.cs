using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.IServices;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Vendor")]
    public class PackagingController : ControllerBase
    {
        private readonly IDataService _dataService;

        public PackagingController(IDataService dataService)
        {
            _dataService = dataService;
        }


        [HttpPost("SaveDraft")]
        public async Task<IActionResult> SaveDraft([FromBody] PackagingEntryDto dto)
        {
            var vendorClaim = User.FindFirstValue("vendorId");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)?? User.FindFirstValue("usrId");

            if (!int.TryParse(vendorClaim, out int vendorId) || vendorId <= 0 || string.IsNullOrEmpty(userId))
            {
                return Unauthorized(ApiResponseBuilder.GenerateUnAuthorized("Unauthorized","Invalid vendor or user details"));
            }

            if (dto.VendorItemId <= 0)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest( "Save Draft Failed","VendorItemId is required"));
            }

            if (dto.Id.HasValue && dto.Id.Value <= 0)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Save Draft Failed","Invalid packaging id"));
            }

            try
            {
                var id = await _dataService.PackagingService.SaveDraftAsync(dto, vendorId, userId);

                var message = dto.Id.HasValue? "Draft updated successfully": "Draft saved successfully";

                return Ok(ApiResponseBuilder.GenerateOK(new { Id = id },200, "Success",message));
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(403, ApiResponseBuilder.GenerateForbidden("Access Denied","Invalid vendor item or packaging document"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Save Draft Failed",ex.Message));
            }
        }
        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vendorClaim = User.FindFirstValue("vendorId");

            if (!int.TryParse(vendorClaim, out int vendorId) || vendorId <= 0)
            {
                return Unauthorized(ApiResponseBuilder.GenerateUnAuthorized("Unauthorized", "Invalid vendor"));
            }

            if (id <= 0)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Invalid Request", "Invalid packaging id"));
            }

            var result = await _dataService.PackagingService.GetByIdAsync(id, vendorId);

            if (result == null)
            {
                return NotFound(ApiResponseBuilder.GenerateNotfound("Not Found", "Packaging document not found"));
            }

            return Ok(ApiResponseBuilder.GenerateOK(result, 200, "Success", "Packaging details retrieved successfully"));
        }

        [HttpGet("GetDrafts")]
        public async Task<IActionResult> GetDrafts()
        {
            var vendorClaim = User.FindFirstValue("vendorId");

            if (!int.TryParse(vendorClaim, out int vendorId) || vendorId <= 0)
            {
                return Unauthorized(ApiResponseBuilder.GenerateUnAuthorized("Unauthorized", "Invalid vendor"));
            }

            var result = await _dataService.PackagingService.GetDraftsAsync(vendorId);

            return Ok(ApiResponseBuilder.GenerateOK(result,200,"Success", "Drafts retrieved successfully"));
        }
    }
}