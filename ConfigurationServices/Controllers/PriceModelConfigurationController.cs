using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PriceModelConfigurationController : ControllerBase
    {
        private readonly IPriceModelConfigurationService _priceModelConfigurationService;
        public PriceModelConfigurationController(IPriceModelConfigurationService priceModelConfigurationService)
        {
            _priceModelConfigurationService = priceModelConfigurationService;
        }

        [HttpGet]
        [Route("GetPriceModelConfig")]
        public async Task<IActionResult> GetPriceModelConfig()
        {
            var priceModelConfig = await _priceModelConfigurationService.GetPriceModelConfigAsync();
            APIResponse result = new APIResponse()
            {
                Success = priceModelConfig.Success,
                Message = priceModelConfig.Message,
                Result = priceModelConfig.Resource
            };
            return Ok(result);
        }
    }
}
