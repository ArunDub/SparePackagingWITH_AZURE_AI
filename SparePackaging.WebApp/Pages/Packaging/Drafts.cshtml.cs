using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Pages.Packaging
{
    [Authorize(Roles = "Vendor")]
    public class DraftsModel : PageModel
    {
        private readonly IPackagingService _packagingService;

        public DraftsModel(IPackagingService packagingService)
        {
            _packagingService = packagingService;
        }

        public IEnumerable<PackagingDraftVm> Drafts { get; set; }
            = Enumerable.Empty<PackagingDraftVm>();

        public string? ErrorMessage { get; set; }

        public async Task OnGetAsync()
        {
            try
            {
                Drafts = await _packagingService.GetDraftsAsync();
            }
            catch (HttpRequestException)
            {
                ErrorMessage = "Unable to retrieve draft documents.";
            }
        }
    }
}