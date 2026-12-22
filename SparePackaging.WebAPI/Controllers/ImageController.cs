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

                // 4. Verify vendor item ownership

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

                // 5. Upload temporary image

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
                        cancellationToken);

                // 6. Return success response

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
                _logger.LogError(ex, "Image upload failed.");

                return StatusCode(
                    500,
                    ApiResponseBuilder.GenerateInternalServerError(
                        null!,
                        500,
                        "Image upload failed",
                        "An unexpected error occurred."));
            }
        }


        [HttpGet("Preview/{uploadToken}")]
        public async Task<IActionResult> Preview(string uploadToken,CancellationToken cancellationToken)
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

                Response.Headers["X-Content-Type-Options"] = "nosniff";

                // 4. Return image content

                return File(
                    result.Content,
                    result.ContentType);
            }
            catch (Exception ex)
                when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex, "Image preview failed.");

                return StatusCode(
                    500,
                    ApiResponseBuilder.GenerateInternalServerError(
                        null!,
                        500,
                        "Preview failed",
                        "An unexpected error occurred."));
            }
        }
        [HttpDelete("RemoveTemporary/{uploadToken}")]
        public async Task<IActionResult> RemoveTemporary(
    string uploadToken,
    CancellationToken cancellationToken)
        {
            try
            {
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
                _logger.LogError(ex, "Image remove failed.");

                return StatusCode(
                    500,
                    ApiResponseBuilder.GenerateInternalServerError(
                        null!,
                        500,
                        "Remove failed",
                        "An unexpected error occurred."));
            }
        }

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
    }
}