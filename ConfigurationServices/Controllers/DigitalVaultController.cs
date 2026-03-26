using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DigitalVaultController : ControllerBase
    {
        private readonly IDigitalVaultService _digitalVaultService;
        public DigitalVaultController(IDigitalVaultService digitalVaultService)
        {
            _digitalVaultService = digitalVaultService;
        }

        [HttpGet]
        [Route("GetDigitalVaultConfig")]
        public async Task<IActionResult> GetDigitalVaultConfig()
        {
            var digitalVaultConfig = await _digitalVaultService.GetDigitalVaultConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = digitalVaultConfig.Success,
                Message = digitalVaultConfig.Message,
                Result = digitalVaultConfig.Resource
            };
            return Ok(result);
        }
    }
}
