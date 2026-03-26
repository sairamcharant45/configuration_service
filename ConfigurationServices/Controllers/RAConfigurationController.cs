using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RAConfigurationController : ControllerBase
    {
        private readonly IRAConfigurationService _rAConfigurationService;

        public RAConfigurationController(IRAConfigurationService rAConfigurationService)
        {
            _rAConfigurationService = rAConfigurationService;
        }

        [HttpGet]
        [Route("GetDigitalOnboardingConfig")]
        public async Task<IActionResult> GetDigitalOnboardingConfig()
        {
            var digitalOnboardingConfig = await _rAConfigurationService.GetDigitalOnboardingConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = digitalOnboardingConfig.Success,
                Message = digitalOnboardingConfig.Message,
                Result = digitalOnboardingConfig.Resource
            };
            return Ok(result);
        }

        [HttpGet]
        [Route("GetSubscriberGeneralConfig")]
        public async Task<IActionResult> GetSubscriberGeneralConfig()
        {
            var subscriberGeneralConfig = await _rAConfigurationService.GetSubscriberGeneralConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = subscriberGeneralConfig.Success,
                Message = subscriberGeneralConfig.Message,
                Result = subscriberGeneralConfig.Resource
            };
            return Ok(result);
        }

        [HttpGet]
        [Route("GetCertificateConfig")]
        public async Task<IActionResult> GetCertificateConfig()
        {
            var certificateConfig = await _rAConfigurationService.GetCertificateConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = certificateConfig.Success,
                Message = certificateConfig.Message,
                Result = certificateConfig.Resource
            };
            return Ok(result);
        }
    }
}
