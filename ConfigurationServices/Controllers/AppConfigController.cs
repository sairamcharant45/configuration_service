using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppConfigController : ControllerBase
    {
        private readonly IAppConfigurationService _appConfigurationService;
        public AppConfigController(IAppConfigurationService appConfigurationService)
        {
            _appConfigurationService = appConfigurationService;
        }
        [HttpGet]
        [Route("GetMobileAppVersionConfigList")]
        public async Task<IActionResult> GetMobileAppConfigList()
        {
            var result = await _appConfigurationService.GetAppConfigList();

            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };

            return Ok(response);
        }

        [HttpGet]
        [Route("GetMobileAppVersionConfigById")]
        public async Task<IActionResult> GetMobileAppConfigById(int Id)
        {
            var result = await _appConfigurationService.GetAppConfigById(Id);
            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };
            return Ok(response);
        }

        [HttpPost]
        [Route("CreateMobileAppVersionConfig")]
        public async Task<IActionResult> CreateMobileAppConfig(AppConfig appConfig)
        {
            var result = await _appConfigurationService.CreateAppConfig(appConfig);

            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };

            return Ok(response);
        }

        [HttpPost]
        [Route("UpdateMobileAppVersionConfig")]
        public async Task<IActionResult> UpdateMobileAppConfig(AppConfig appConfig)
        {
            var result = await _appConfigurationService.UpdateAppConfig(appConfig);

            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };

            return Ok(response);
        }
    }
}
