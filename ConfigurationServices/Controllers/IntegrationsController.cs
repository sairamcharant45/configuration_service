using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntegrationsController : ControllerBase
    {
        private readonly ISMTPService _smtpService;
        private readonly IFCMService _fcmService;
        private readonly IDatabaseConfigService _databaseConfigService;
        private readonly IMobileAppConfigurationService _mobileAppConfigurationService;
        private readonly IIntegrationService _integrationService;

        public IntegrationsController(ISMTPService smtpService,
            IFCMService fcmService,
            IMobileAppConfigurationService mobileAppConfigurationService,
            IDatabaseConfigService databaseConfigService,
            IIntegrationService integrationService)
        {
            _smtpService = smtpService;
            _fcmService = fcmService;
            _mobileAppConfigurationService = mobileAppConfigurationService;
            _databaseConfigService = databaseConfigService;
            _integrationService = integrationService;
        }

        // Config Details
        [HttpGet]
        [Route("GetConfigByName")]
        public async Task<IActionResult> GetConfigByName(string name)
        {
            var config = await _mobileAppConfigurationService.GetConfigByName(name);
            APIResponse result = new APIResponse();
            result.Success = config.Success;
            result.Result = config.Resource;
            result.Message = config.Message;
            return Ok(result);
        }
        [HttpPost]
        [Route("UpdateConfigByName")]
        public async Task<IActionResult> UpdateConfigByName(UpdateConfigDTO updateConfigDTO)
        {
            var config = await _mobileAppConfigurationService.UpdateConfigByName(updateConfigDTO);
            APIResponse result = new APIResponse();
            result.Success = config.Success;
            result.Result = config.Resource;
            result.Message = config.Message;
            return Ok(result);
        }

        // Database Config by Name
        [HttpGet]
        [Route("GetDatabaseConfigByName")]
        public async Task<IActionResult> GetDatabaseConfigByName(string dbname)
        {
            var res = await _databaseConfigService.GetDatabaseConfigByNameAsync(dbname);
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }


        [HttpPost]
        [Route("UpdateDatabaseConfigByName")]
        public async Task<IActionResult> UpdateDatabaseConfigByName(UpdateConfigDTO updateConfigDTO)
        {
            var config = await _databaseConfigService.UpdateDatabaseConfigByNameAsync(updateConfigDTO);
            APIResponse result = new APIResponse();
            result.Success = config.Success;
            result.Result = config.Resource;
            result.Message = config.Message;
            return Ok(result);
        }

        // All Database Config
        [HttpGet]
        [Route("GetAllDatabasesConfig")]
        public async Task<IActionResult> GetDatabaseConfig()
        {
            var res = await _databaseConfigService.GetDatabaseConfigListAsync();
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }


        [HttpPost]
        [Route("UpdateDatabaseConfig")]
        public async Task<IActionResult> UpdateDatabaseConfig([FromBody] string data)
        {
            var res = await _databaseConfigService.UpdateDatabaseConfigListAsync(data);
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }

        [HttpGet]
        [Route("GetSmtpConfig")]
        public async Task<IActionResult> GetSmtpConfig()
        {
            var smtpConfig=await _smtpService.GetSMTPConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = smtpConfig.Success,
                Message = smtpConfig.Message,
                Result=smtpConfig.Resource
            };
            return Ok(result);
        }

        [HttpGet]
        [Route("GetFcmConfig")]
        public async Task<IActionResult> GetFcmConfig()
        {
            var smtpConfig = await _fcmService.GetFCMConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = smtpConfig.Success,
                Message = smtpConfig.Message,
                Result = smtpConfig.Resource
            };
            return Ok(result);
        }

        [HttpGet]
        [Route("GetSmsConfig")]
        public async Task<IActionResult> GetSmsConfig()
        {
            var smsConfig = await _integrationService.GetSMSConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = smsConfig.Success,
                Message = smsConfig.Message,
                Result = smsConfig.Resource
            };
            return Ok(result);
        }

        [HttpGet]
        [Route("GetPaymentConfig")]
        public async Task<IActionResult> GetPaymentConfig()
        {
            var paymentConfig = await _integrationService.GetPaymentConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = paymentConfig.Success,
                Message = paymentConfig.Message,
                Result = paymentConfig.Resource
            };
            return Ok(result);
        }

    }
}
