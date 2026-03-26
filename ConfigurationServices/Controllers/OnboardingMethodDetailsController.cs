using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using ConfigurationServices.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OnboardingMethodDetailsController : ControllerBase
    {
        private readonly IOnboardingMethodsService _onboardingMethodsService;

        public OnboardingMethodDetailsController(IOnboardingMethodsService onboardingMethodsService)
        {
            _onboardingMethodsService = onboardingMethodsService;
        }

        [HttpGet]
        [Route("GetOnboardingMethodDetailsList")]
        public async Task<IActionResult> GetOnboardingMethodDetailsList()
        {
            var result = await _onboardingMethodsService.GetOnboardingMethodsListAsync();

            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };

            return Ok(response);
        }

        [HttpGet]
        [Route("GetOnboardingMethodDetailsById")]
        public async Task<IActionResult> GetOnboardingMethodDetailsById(int id)
        {
            var result = await _onboardingMethodsService.GetOnboardingMethodByIdAsync(id);
            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };
            return Ok(response);
        }

        [HttpGet]
        [Route("GetOnboardingMethodDetailsByName")]
        public async Task<IActionResult> GetOnboardingMethodDetailsByName(string methodName)
        {
            var result = await _onboardingMethodsService.GetOnboardingMethodByNameAsync(methodName);
            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };
            return Ok(response);
        }

        [HttpPost]
        [Route("CreateOnboardingMethodDetails")]
        public async Task<IActionResult> CreateOnboardingMethodDetails(OnboardingMethodDTO config)
        {
            var result = await _onboardingMethodsService.CreateOnboardingMethod(config);

            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };

            return Ok(response);
        }

        [HttpPost]
        [Route("UpdateOnboardingMethodDetails")]
        public async Task<IActionResult> UpdateOnboardingMethodDetails(OnboardingMethodDTO conifgDto)
        {
            var result = await _onboardingMethodsService.UpdateOnboardingMethodDetailsByIdAsync(conifgDto);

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
