using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using SparePackaging.Application.Dtos;
using SparePackaging.Application.Helpers;
using SparePackaging.Application.Helpers.Extensions;
using SparePackaging.Application.IServices;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SparePackaging.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorMasterController : ControllerBase
    {
        private readonly IDataService _service;
        public VendorMasterController(IDataService service)
        {
            _service = service;
        }
        // GET: api/VendorMaster/Get
        [HttpGet]
        [Authorize(Roles ="Admin")]
        public async Task<IActionResult>Get()
        {
            var modelvms =await _service.VendorMasterService.GetAllAsync();
            if(modelvms==null|| modelvms.Count==0)
            {
                return NotFound(ApiResponseBuilder.GenerateNotfound("Get failed","Record not found"));
            }
            else
            {
                return Ok(ApiResponseBuilder.GenerateOK(modelvms, 200, "Ok", $"{modelvms.Count}record(s) fetched"));
            }
        }
        [HttpGet("VendorCode")]
        public async Task <IActionResult>Get(string VendorCode)
        {
            if(VendorCode==null)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Get failed", "Invalid input"));
            }
            var modelvm =await _service.VendorMasterService.GetVendorMasterByVendorCodeAsync(VendorCode);
            if(modelvm==null)
            {
                return NotFound(ApiResponseBuilder.GenerateNotfound("Get failed", "Record not found"));
            }
            else
            {
                return Ok(ApiResponseBuilder.GenerateOK(modelvm, 200, "Ok", $"with-Id-{VendorCode}Record fetchd"));
            }
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create([FromBody]VendorMasterDto dto)
        {
            if(dto==null)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Get Failed", "Invalid input"));
            }
            if(!ModelState.IsValid)
            {
                var errors = ModelState.GetModelStateError();
                var msgBuilder = new StringBuilder();
                if(errors!=null && errors.Count > 0)
                {
                    foreach(var error in errors)
                    {
                        msgBuilder.AppendLine(error.ToString());
                    }
                    return BadRequest(ApiResponseBuilder.GenerateBadRequest("Create failed", msgBuilder.ToString()));
                }
            }    
            var createdDto = _service.VendorMasterService.CreateAsync(dto);
            if(createdDto==null)
            {
                return BadRequest(ApiResponseBuilder.GenerateBadRequest("Create failed", "Some errors occurs"));
            }
            else
            {
                return Ok(ApiResponseBuilder.GenerateOK(createdDto, 200, "Created successfully", $"Record Created"));
            }
        }
    }
}
