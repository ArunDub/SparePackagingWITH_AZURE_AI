using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.IServices;
using System.Threading.Tasks;

namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Vendor")]
    public class CountryMasterController : ControllerBase
    {
        private readonly IDataService _dataService;

        public CountryMasterController(IDataService dataService)
        {
            _dataService = dataService;
        }

        [HttpGet]
        public async Task<IActionResult> GetCountries()
        {
            var result = await _dataService.CountryMasterService.GetCountriesAsync();

            return Ok(ApiResponseBuilder.GenerateOK(result,200,"Success","Countries retrieved successfully"));
        }
    }
}