using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SparePackaging.Application.ViewModels;
using SparePackaging.WebApp.Services.Interfaces;
namespace SparePackaging.WebApp.Pages.Vendor
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly IVendorMasterService _service;

        public IndexModel(IVendorMasterService service)
        {
            _service = service;
        }

        public IEnumerable<VendorMasterVm> Vendors { get; set; } = Enumerable.Empty<VendorMasterVm>();

        public async Task OnGetAsync()
        {
            Vendors = await _service.GetAllAsync();
        }
    }
}