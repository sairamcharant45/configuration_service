using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class BannersController : ControllerBase
    {
        private readonly IBannerConfigurationService _bannerService;

        public BannersController(IBannerConfigurationService bannerService)
        {
            _bannerService = bannerService;
        }

        [HttpGet("GetLatestBanners")]
        public async Task<IActionResult> GetLatestBanners([FromQuery] string? bannerId)
        {
            var result = await _bannerService.GetLatestBannersAsync(bannerId);
            APIResponse response = new APIResponse()
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            };
            return Ok(response);
        }

        [HttpPost("AddBanner")]
        public async Task<IActionResult> AddBanner([FromBody] AddBannerRequestDTO request)
        {
            var result = await _bannerService.AddBannerAsync(request);

            return Ok(new APIResponse
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            });
        }

        [HttpPost("UpdateBannerTexts")]
        public async Task<IActionResult> UpdateBannerTexts([FromBody] UpdateBannerRequestDTO request)
        {
            var result = await _bannerService.UpdateBannerAsync(request);

            return Ok(new APIResponse
            {
                Success = result.Success,
                Message = result.Message,
                Result = result.Resource
            });
        }

        [HttpGet("GetLatestBannerTexts")]
        public async Task<IActionResult> GetLatestBannerTexts([FromQuery] string? bannerTextId,
            [FromHeader(Name = "Accept-Language")] string? acceptLanguage)
        {
            bool isArabic = !string.IsNullOrEmpty(acceptLanguage) &&
                            acceptLanguage.StartsWith("ar", StringComparison.OrdinalIgnoreCase);

            var result = await _bannerService.GetLatestBannerTextsAsync(bannerTextId, isArabic);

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
