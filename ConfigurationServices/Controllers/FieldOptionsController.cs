using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ConfigurationServices.Core.Domain.Models;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FieldOptionsController : ControllerBase
    {
        private readonly IFieldOptionsService _fieldOptionsService;

        public FieldOptionsController(IFieldOptionsService fieldOptionsService)
        {
            _fieldOptionsService = fieldOptionsService;
        }

        [HttpGet]
        [Route("GetFieldOptionsByName")]
        public async Task<IActionResult> GetFieldOptionsByName(string fieldName)
        {
            var result = await _fieldOptionsService.GetFieldOptionsByNameAsync(fieldName);
            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };
            return Ok(response);
        }

        //[HttpPost]
        //[Route("UpdateFieldOptionsByName")]
        //public async Task<IActionResult> UpdateFieldOptionsByName(FieldOption conifgDto)
        //{
        //    var result = await _fieldOptionsService.UpdateFieldOptionsByNameAsync(conifgDto);
        //    APIResponse response = new APIResponse()
        //    {
        //        Success = result.Success,
        //        Message = result.Message,
        //        Result = result.Resource
        //    };

        //    return Ok(response);
        //}
    }
}
