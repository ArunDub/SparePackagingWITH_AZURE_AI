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


        // ==========================================
        // SAVE DRAFT
        // ==========================================

        [HttpPost("SaveDraft")]
        public async Task<IActionResult> SaveDraft(
            [FromBody] PackagingEntryDto dto)
        {
            var vendorClaim =
                User.FindFirstValue("vendorId");

            var userId =
                User.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? User.FindFirstValue("usrId");

            if (!int.TryParse(vendorClaim, out int vendorId)
                || vendorId <= 0
                || string.IsNullOrEmpty(userId))
            {
                return Unauthorized(
                    ApiResponseBuilder.GenerateUnAuthorized(
                        "Unauthorized",
                        "Invalid vendor or user details"));
            }

            if (dto.VendorItemId <= 0)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Save Draft Failed",
                        "VendorItemId is required"));
            }

            if (dto.Id.HasValue && dto.Id.Value <= 0)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Save Draft Failed",
                        "Invalid packaging id"));
            }

            try
            {
                var id = await _dataService.PackagingService
                    .SaveDraftAsync(dto, vendorId, userId);

                var message = dto.Id.HasValue
                    ? "Draft updated successfully"
                    : "Draft saved successfully";

                return Ok(
                    ApiResponseBuilder.GenerateOK(
                        new { Id = id },
                        200,
                        "Success",
                        message));
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(
                    403,
                    ApiResponseBuilder.GenerateForbidden(
                        "Access Denied",
                        "Invalid vendor item or packaging document"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Save Draft Failed",
                        ex.Message));
            }
        }


        // ==========================================
        // FINAL SUBMIT
        // ==========================================

        [HttpPost("FinalSubmit")]
        public async Task<IActionResult> FinalSubmit(
            [FromBody] PackagingEntryDto dto)
        {
            var vendorClaim =
                User.FindFirstValue("vendorId");

            var userId =
                User.FindFirstValue("usrId")
                ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!int.TryParse(vendorClaim, out int vendorId)
                || vendorId <= 0
                || string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(
                    ApiResponseBuilder.GenerateUnAuthorized(
                        "Unauthorized",
                        "Invalid vendor or user details"));
            }

            if (dto.VendorItemId <= 0)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Final Submit Failed",
                        "VendorItemId is required"));
            }

            if (dto.Id.HasValue && dto.Id.Value <= 0)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Final Submit Failed",
                        "Invalid packaging id"));
            }

            try
            {
                var id = await _dataService.PackagingService
                    .FinalSubmitAsync(dto, vendorId, userId);

                return Ok(
                    ApiResponseBuilder.GenerateOK(
                        new { Id = id },
                        200,
                        "Success",
                        "Packaging document submitted successfully."));
            }
            catch (UnauthorizedAccessException)
            {
                return StatusCode(
                    403,
                    ApiResponseBuilder.GenerateForbidden(
                        "Access Denied",
                        "Invalid vendor item or packaging document"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Final Submit Failed",
                        ex.Message));
            }
        }


        // ==========================================
        // GET PACKAGING DOCUMENT BY ID
        // ==========================================

        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vendorClaim =
                User.FindFirstValue("vendorId");

            if (!int.TryParse(vendorClaim, out int vendorId)
                || vendorId <= 0)
            {
                return Unauthorized(
                    ApiResponseBuilder.GenerateUnAuthorized(
                        "Unauthorized",
                        "Invalid vendor"));
            }

            if (id <= 0)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Invalid Request",
                        "Invalid packaging id"));
            }

            var result = await _dataService.PackagingService
                .GetByIdAsync(id, vendorId);

            if (result == null)
            {
                return NotFound(
                    ApiResponseBuilder.GenerateNotfound(
                        "Not Found",
                        "Packaging document not found"));
            }

            return Ok(
                ApiResponseBuilder.GenerateOK(
                    result,
                    200,
                    "Success",
                    "Packaging details retrieved successfully"));
        }


        // ==========================================
        // GET DRAFT DOCUMENTS
        // ==========================================

        [HttpGet("GetDrafts")]
        public async Task<IActionResult> GetDrafts()
        {
            var vendorClaim =
                User.FindFirstValue("vendorId");

            if (!int.TryParse(vendorClaim, out int vendorId)
                || vendorId <= 0)
            {
                return Unauthorized(
                    ApiResponseBuilder.GenerateUnAuthorized(
                        "Unauthorized",
                        "Invalid vendor"));
            }

            var result = await _dataService.PackagingService
                .GetDraftsAsync(vendorId);

            return Ok(
                ApiResponseBuilder.GenerateOK(
                    result,
                    200,
                    "Success",
                    "Drafts retrieved successfully"));
        }


        // ==========================================
        // GET SAVED DRAFT IMAGE
        // ==========================================

        [HttpGet("{documentId:int}/images/{imageId:int}")]
        public async Task<IActionResult> GetDraftImage(
            int documentId,
            int imageId)
        {
            var vendorClaim =
                User.FindFirstValue("vendorId");

            if (!int.TryParse(vendorClaim, out int vendorId)
                || vendorId <= 0)
            {
                return Unauthorized(
                    ApiResponseBuilder.GenerateUnAuthorized(
                        "Unauthorized",
                        "Invalid vendor"));
            }

            if (documentId <= 0 || imageId <= 0)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Invalid Request",
                        "Invalid document or image id"));
            }

            var result = await _dataService.PackagingService
                .GetDraftImageAsync(
                    documentId,
                    imageId,
                    vendorId);

            if (result == null)
            {
                return NotFound();
            }

            Response.Headers["Cache-Control"] = "no-store";

            Response.Headers["X-Content-Type-Options"] =
                "nosniff";

            return File(result.Content,result.ContentType);
        }
        [HttpGet("GetSubmitted")]
        public async Task<IActionResult> GetSubmitted()
        {
            var vendorClaim =
                User.FindFirstValue("vendorId");

            if (!int.TryParse(vendorClaim, out int vendorId)
                || vendorId <= 0)
            {
                return Unauthorized(
                    ApiResponseBuilder.GenerateUnAuthorized(
                        "Unauthorized",
                        "Invalid vendor"));
            }

            var result = await _dataService.PackagingService
                .GetSubmittedAsync(vendorId);

            return Ok(
                ApiResponseBuilder.GenerateOK(
                    result,
                    200,
                    "Success",
                    "Submitted documents retrieved successfully"));
        }
    }
}