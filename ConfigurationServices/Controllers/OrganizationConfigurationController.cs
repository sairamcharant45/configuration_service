using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.Domain.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrganizationConfigurationController : ControllerBase
    {
        private readonly IOrganizationConfigurationService _organizationConfigurationService;
        public OrganizationConfigurationController(IOrganizationConfigurationService organizationConfigurationService)
        {
            _organizationConfigurationService = organizationConfigurationService;
        }

        [HttpGet]
        [Route("GetOrganizationConfig")]
        public async Task<IActionResult> GetOrganizationConfig()
        {
            var priceModelConfig = await _organizationConfigurationService.GetOrganizationConfigAsync();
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
