using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.IServices;
using System.Threading.Tasks;

namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IDataService _Service;
        private readonly UserManager<ApplicationUser> _userManager;
        public DashboardController(IDataService Service, UserManager<ApplicationUser> userManager)
        {
            _Service = Service;
            _userManager = userManager;
        }
        [HttpGet("Admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult>GetAdminDashBoard()
        {
            var DashBoard = new DashboardDto();
            DashBoard.TotalVendors = await _Service.VendorMasterService.CountAsync();
            DashBoard.TotalVendorItems = await _Service.VendorItemService.CountAsync();
            return Ok(ApiResponseBuilder.GenerateOK(DashBoard,200,"Ok","DashBoard Data Fetch Successfully"));
        }
        [HttpGet("Vendor")]
        [Authorize(Roles = "Vendor")]
        public async Task<IActionResult> GetVendorDashBoard()
        {
            var userId = User.FindFirst("usrId")?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                
                return Unauthorized(ApiResponseBuilder.GenerateUnAuthorized("Unauthorized","User identity not found"));
            }

            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.VendorId<=0 || !user.IsActive)
            {
                return StatusCode(403, ApiResponseBuilder.GenerateForbidden("Access Denied","You are not authorized to access this dashboard"));
            }

            var vendorId = user.VendorId;

            var DashBoard = new DashboardDto();

            DashBoard.TotalVendorItems = await _Service.VendorItemService.CountAsync(x => x.VendorId == vendorId);

            return Ok(ApiResponseBuilder.GenerateOK(DashBoard, 200, "Ok","DashBoard Data Fetch Successfully"));
        }
    }
}
