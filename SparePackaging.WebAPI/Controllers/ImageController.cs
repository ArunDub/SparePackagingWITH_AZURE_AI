using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.IServices;
using SparePackaging.WebAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Vendor")]
    public class ImageController : ControllerBase
    {
        private readonly IImageStorageService _imageStorageService;
        private readonly IDataService _dataService;
        private readonly ILogger<ImageController> _logger;

        public ImageController(
            IImageStorageService imageStorageService,
            IDataService dataService,
            ILogger<ImageController> logger)
        {
            _imageStorageService = imageStorageService;
            _dataService = dataService;
            _logger = logger;
        }


        // ==========================================
        // UPLOAD TEMPORARY IMAGE
        // ==========================================

        [HttpPost("UploadTemporary")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(6 * 1024 * 1024)]
        [RequestFormLimits(
            MultipartBodyLengthLimit = 6 * 1024 * 1024)]
        public async Task<IActionResult> UploadTemporary(
            [FromForm] TemporaryImageUploadRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1. Get vendor identity

                var vendorClaim =
                    User.FindFirst("vendorId")?.Value;

                var userId =
                    User.FindFirst("usrId")?.Value
                    ?? User.FindFirst(
                        ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(vendorClaim, out int vendorId)
                    || vendorId <= 0
                    || string.IsNullOrWhiteSpace(userId))
                {
                    return Unauthorized(
                        ApiResponseBuilder.GenerateUnAuthorized(
                            "Upload failed",
                            "Invalid vendor information."));
                }


                // 2. Validate file

                var file = request.File;

                if (file == null || file.Length == 0)
                {
                    return BadRequest(
                        ApiResponseBuilder.GenerateBadRequest(
                            "Upload failed",
                            "Please select an image."));
                }


                // 3. Validate packaging section

                if (!IsValidSection(request.SectionKey))
                {
                    return BadRequest(
                        ApiResponseBuilder.GenerateBadRequest(
                            "Upload failed",
                            "Invalid packaging section."));
                }


                // 4. Validate image type and image sequence

                if (!IsValidImageSlot(
                        request.SectionKey,
                        request.ImageType,
                        request.ImageSequence))
                {
                    return BadRequest(
                        ApiResponseBuilder.GenerateBadRequest(
                            "Upload failed",
                            "Invalid image type or image sequence."));
                }


                // 5. Verify vendor item ownership

                var vendorItems = await _dataService
                    .VendorItemService
                    .GetVendorItemByvendorCodeAsync(vendorId);

                if (!vendorItems.Any(
                    x => x.Id == request.VendorItemId))
                {
                    return StatusCode(
                        403,
                        ApiResponseBuilder.GenerateForbidden(
                            "Upload failed",
                            "Invalid vendor item."));
                }


                // 6. Upload temporary image

                using var stream = file.OpenReadStream();

                var result = await _imageStorageService
                    .UploadTemporaryAsync(
                        stream,
                        file.FileName,
                        vendorId,
                        userId,
                        request.VendorItemId,
                        request.SectionKey,
                        request.ImageType,
                        request.ImageSequence,
                        cancellationToken);


                // 7. Return success response

                return Ok(
                    ApiResponseBuilder.GenerateOK(
                        result,
                        200,
                        "Success",
                        "Image uploaded successfully"));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(
                    ApiResponseBuilder.GenerateBadRequest(
                        "Image upload failed",
                        ex.Message));
            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Image upload failed.");

                return StatusCode(
                    500,
                    ApiResponseBuilder.GenerateInternalServerError(
                        null!,
                        500,
                        "Image upload failed",
                        "An unexpected error occurred."));
            }
        }


        // ==========================================
        // PREVIEW TEMPORARY IMAGE
        // ==========================================

        [HttpGet("Preview/{uploadToken}")]
        public async Task<IActionResult> Preview(
            string uploadToken,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1. Get vendor identity

                var vendorClaim =
                    User.FindFirst("vendorId")?.Value;

                var userId =
                    User.FindFirst("usrId")?.Value
                    ?? User.FindFirst(
                        ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(vendorClaim, out int vendorId)
                    || vendorId <= 0
                    || string.IsNullOrWhiteSpace(userId))
                {
                    return Unauthorized(
                        ApiResponseBuilder.GenerateUnAuthorized(
                            "Preview failed",
                            "Invalid vendor information."));
                }


                // 2. Retrieve image

                var result = await _imageStorageService
                    .GetTemporaryAsync(
                        uploadToken,
                        vendorId,
                        userId,
                        cancellationToken);

                if (result == null)
                {
                    return NotFound(
                        ApiResponseBuilder.GenerateNotfound(
                            "Image not found",
                            "Image is unavailable or expired."));
                }


                // 3. Prevent caching of temporary image

                Response.Headers["Cache-Control"] = "no-store";

                Response.Headers["X-Content-Type-Options"] =
                    "nosniff";


                // 4. Return image content

                return File(
                    result.Content,
                    result.ContentType);
            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Image preview failed.");

                return StatusCode(
                    500,
                    ApiResponseBuilder.GenerateInternalServerError(
                        null!,
                        500,
                        "Preview failed",
                        "An unexpected error occurred."));
            }
        }


        // ==========================================
        // REMOVE TEMPORARY IMAGE
        // ==========================================

        [HttpDelete("RemoveTemporary/{uploadToken}")]
        public async Task<IActionResult> RemoveTemporary(
            string uploadToken,
            CancellationToken cancellationToken)
        {
            try
            {
                // 1. Get vendor identity

                var vendorClaim =
                    User.FindFirst("vendorId")?.Value;

                var userId =
                    User.FindFirst("usrId")?.Value
                    ?? User.FindFirst(
                        ClaimTypes.NameIdentifier)?.Value;

                if (!int.TryParse(vendorClaim, out int vendorId)
                    || vendorId <= 0
                    || string.IsNullOrWhiteSpace(userId))
                {
                    return Unauthorized(
                        ApiResponseBuilder.GenerateUnAuthorized(
                            "Remove failed",
                            "Invalid vendor information."));
                }


                // 2. Remove temporary image

                var result = await _imageStorageService
                    .RemoveTemporaryAsync(
                        uploadToken,
                        vendorId,
                        userId,
                        cancellationToken);

                if (!result)
                {
                    return NotFound(
                        ApiResponseBuilder.GenerateNotfound(
                            "Remove failed",
                            "Image is unavailable or expired."));
                }


                // 3. Return success response

                return Ok(
                    ApiResponseBuilder.GenerateOK(
                        new { uploadToken },
                        200,
                        "Success",
                        "Image removed successfully"));
            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                _logger.LogError(
                    ex,
                    "Image remove failed.");

                return StatusCode(
                    500,
                    ApiResponseBuilder.GenerateInternalServerError(
                        null!,
                        500,
                        "Remove failed",
                        "An unexpected error occurred."));
            }
        }


        // ==========================================
        // VALIDATE PACKAGING SECTION
        // ==========================================

        private bool IsValidSection(string sectionKey)
        {
            var sections = new HashSet<string>
            {
                "Primary",
                "Secondary",
                "Tertiary",
                "Additional:1",
                "Additional:2",
                "Additional:3",
                "Additional:4",
                "Additional:5",
                "Additional:6",
                "Additional:7",
                "Additional:8",
                "Corrugated",
                "Others"
            };

            return sections.Contains(sectionKey);
        }


        // ==========================================
        // VALIDATE IMAGE TYPE AND SEQUENCE
        // ==========================================

        private bool IsValidImageSlot(
            string sectionKey,
            string imageType,
            int imageSequence)
        {
            // Primary and Secondary:
            // Packaging Photo = 1
            // Orientation Photo = 2
            // EPR Photo = 3

            if (sectionKey == "Primary" ||
                sectionKey == "Secondary")
            {
                return imageType switch
                {
                    "Packaging" => imageSequence == 1 ||
                                   imageSequence == 2,

                    "EPR" => imageSequence == 3,

                    _ => false
                };
            }


            // Tertiary, Additional, Corrugated and Others:
            // Packaging Photo = 1
            // EPR Photo = 2

            return imageType switch
            {
                "Packaging" => imageSequence == 1,

                "EPR" => imageSequence == 2,

                _ => false
            };
        }
    }
}