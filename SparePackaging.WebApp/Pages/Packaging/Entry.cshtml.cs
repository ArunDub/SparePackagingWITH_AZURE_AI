using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using SparePackaging.Application.Dtos;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Pages.Packaging
{
    [Authorize(Roles = "Vendor")]
    public class EntryModel : PageModel
    {
        private readonly IPackagingService _packagingService;
        private readonly IVendorItemService _vendorItemService;

        private readonly ICountryMasterService _countryMasterService;
        private readonly IPackagingImageService _packagingImageService;
        public List<SelectListItem> Countries { get; set; } = new();
        [BindProperty]
        public bool IsCorrugatedSelected { get; set; }
        public EntryModel(IPackagingService packagingService,IVendorItemService vendorItemService,ICountryMasterService countryMasterService, IPackagingImageService packagingImageService)
        {
            _packagingService = packagingService;
            _vendorItemService = vendorItemService;
            _countryMasterService = countryMasterService;
            _packagingImageService = packagingImageService;
        }

        [BindProperty]
        public PackagingEntryDto Input { get; set; } = new();

        public string? ItemCode { get; set; }

        public bool IsEditMode => Input.Id.HasValue;
        public async Task<IActionResult> OnGetAsync(int? id,int? vendorItemId, bool isTertiary = false)
        {
            // 1. Edit existing draft
            if (id.HasValue)
            {
                var result = await _packagingService
                    .GetByIdAsync(id.Value);

                if (result == null || result.Status != "Draft")
                {
                    return NotFound();
                }

                ItemCode = result.ItemCode;

                Input = new PackagingEntryDto
                {
                    Id = result.Id,
                    VendorItemId = result.VendorItemId,
                    IsTertiary = result.IsTertiary,

                    VendorInformation = result.VendorInformation
                        ?? new VendorInformationDto(),

                    PrimaryPackaging = result.PrimaryPackaging,

                    SecondaryPackaging = result.SecondaryPackaging,

                    TertiaryPackaging = result.TertiaryPackaging,

                    AdditionalPackagings = result.AdditionalPackagings
                        ?? new List<AdditionalPackagingDto>(),

                    Additional11Packaging = result.Additional11Packaging,

                    IsOtherSelected = result.IsOtherSelected,

                    OthersPackaging = result.OthersPackaging
                };

                await LoadCountriesAsync();

                PrepareAdditionalPackagings();

                PrepareOptionalPackagings();

                return Page();

            }

            // 2. Validate vendor item
            if (!vendorItemId.HasValue || vendorItemId.Value <= 0)
            {
                return BadRequest();
            }

            // 3. Verify vendor ownership
            var items = await _vendorItemService.GetMyItemsAsync();

            var item = items.FirstOrDefault(
                x => x.Id == vendorItemId.Value);

            if (item == null)
            {
                return NotFound();
            }

            // 4. Check existing draft
            var drafts = await _packagingService.GetDraftsAsync();

            var existingDraft = drafts.FirstOrDefault(
                x => x.VendorItemId == vendorItemId.Value);

            if (existingDraft != null)
            {
                return RedirectToPage(
                    "/Packaging/Entry",
                    new { id = existingDraft.Id });
            }

            // 5. Prepare new packaging entry
            ItemCode = item.ItemCode;

            Input = new PackagingEntryDto
            {
                VendorItemId = item.Id,

                IsTertiary = isTertiary,

                VendorInformation = new VendorInformationDto
                {
                    VendorName = item.VendorName,

                    ItemNo = item.ItemCode
                }
            };

            await LoadCountriesAsync();

            PrepareAdditionalPackagings();

            PrepareOptionalPackagings();

            return Page();
        }

        public async Task<IActionResult> OnPostSaveDraftAsync()
        {
            // Verify vendor item
            var items = await _vendorItemService.GetMyItemsAsync();

            var item = items.FirstOrDefault(x => x.Id == Input.VendorItemId);

            if (item == null)
            {
                return NotFound();
            }

            ItemCode = item.ItemCode;

            // Check model binding and validation
            if (!ModelState.IsValid)
            {
                return await ReloadEntryAsync();
            }

            // Remove unselected optional packaging
            if (!Input.IsTertiary)
            {
                Input.TertiaryPackaging = null;
            }

            if (!IsCorrugatedSelected)
            {
                Input.Additional11Packaging = null;
            }

            if (!Input.IsOtherSelected)
            {
                Input.OthersPackaging = null;
            }

            try
            {
                int draftId = await _packagingService
                    .SaveDraftAsync(Input);

                TempData["SuccessMessage"] =
                    "Draft saved successfully.";

                return RedirectToPage("/Packaging/Drafts");
            }
            catch (HttpRequestException ex)
            {
                var message =
                    ex.StatusCode == System.Net.HttpStatusCode.BadRequest
                        ? ex.Message
                        : "Unable to save draft. Please try again.";

                ModelState.AddModelError(string.Empty, message);
            }
            catch (InvalidOperationException)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid response received from the server.");
            }

            return await ReloadEntryAsync();
        }

        public async Task<IActionResult> OnPostUploadImageAsync(IFormFile file,int vendorItemId,string sectionKey,string imageType)
        {
            if (file == null || file.Length == 0)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "Please select an image."
                })
                {
                    StatusCode = 400
                };
            }

            try
            {
                using var stream = file.OpenReadStream();

                var result = await _packagingImageService
                    .UploadTemporaryAsync(
                        stream,
                        file.FileName,
                        vendorItemId,
                        sectionKey,
                        imageType);

                return new JsonResult(new
                {
                    success = true,
                    data = result
                });
            }
            catch (HttpRequestException ex)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = ex.StatusCode ==
                        System.Net.HttpStatusCode.BadRequest
                        ? ex.Message
                        : "Image upload failed."
                })
                {
                    StatusCode = ex.StatusCode.HasValue
                        ? (int)ex.StatusCode.Value
                        : 502
                };
            }
        }
        public async Task<IActionResult> OnGetPreviewImageAsync(string uploadToken)
        {
            try
            {
                var result = await _packagingImageService
                    .GetTemporaryAsync(uploadToken);

                if (result == null)
                {
                    return NotFound();
                }

                Response.Headers["Cache-Control"] = "no-store";

                Response.Headers["X-Content-Type-Options"] = "nosniff";

                return File(
                    result.Content,
                    result.ContentType);
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(
                    ex.StatusCode.HasValue
                        ? (int)ex.StatusCode.Value
                        : 502);
            }
        }
        public async Task<IActionResult> OnPostRemoveImageAsync(string uploadToken)
        {
            try
            {
                bool result = await _packagingImageService.RemoveTemporaryAsync(uploadToken);

                return new JsonResult(new
                {
                    success = result,
                    message = result
                        ? "Image removed successfully."
                        : "Image not found or expired."
                })
                {
                    StatusCode = result ? 200 : 404
                };
            }
            catch (HttpRequestException ex)
            {
                return new JsonResult(new
                {
                    success = false,
                    message = "Unable to remove image."
                })
                {
                    StatusCode = ex.StatusCode.HasValue
                        ? (int)ex.StatusCode.Value
                        : 502
                };
            }
        }
        private async Task LoadCountriesAsync()
        {
            var countries = await _countryMasterService.GetCountriesAsync();

            Countries = countries.Select(x => new SelectListItem
            {
                Value = x.Id.ToString(),
                Text = x.CountryName
            }).ToList();
        }
        private void PrepareAdditionalPackagings()
        {
            var types = new Dictionary<int, string>
    {
        { 1, "Bubble Sheet" },
        { 2, "EPE Bag" },
        { 3, "Bubble Bag" },
        { 4, "EPE Foam" },
        { 5, "Poly Bag" },
        { 6, "VCI Bag" },
        { 7, "Anti Rust Paper" },
        { 8, "Silica Gel" }
    };

            var existingItems = Input.AdditionalPackagings;

            Input.AdditionalPackagings = types.Select(type =>
            {
                var existing = existingItems.FirstOrDefault(x => x.ValueId == type.Key);

                return existing ?? new AdditionalPackagingDto
                {
                    ValueId = type.Key,
                    ValueName = type.Value,
                    IsSelected = false
                };

            }).ToList();
        }

        private void PrepareOptionalPackagings()
        {
            IsCorrugatedSelected = Input.Additional11Packaging != null;

            Input.Additional11Packaging ??= new Additional11PackagingDto();

            Input.OthersPackaging ??= new OthersPackagingDto();
        }

        private async Task<IActionResult> ReloadEntryAsync()
        {
            await LoadCountriesAsync();

            Input.Additional11Packaging ??= new Additional11PackagingDto();

            Input.OthersPackaging ??=new OthersPackagingDto();

            return Page();
        }
    }
}