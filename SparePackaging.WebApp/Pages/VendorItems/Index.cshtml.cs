using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Services.Interfaces;

namespace SparePackaging.WebApp.Pages.VendorItems
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IVendorItemService _service;

        public IndexModel(IVendorItemService service)
        {
            _service = service;
        }

        public IEnumerable<VendorItemVm> VendorItems { get; set; } = Enumerable.Empty<VendorItemVm>();

        public async Task OnGetAsync()
        {
            VendorItems = await _service.GetAllAsync();
        }
    }
}