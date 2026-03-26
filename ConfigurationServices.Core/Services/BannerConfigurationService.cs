using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ConfigurationServices.Core.Services
{


    public class BannerConfigurationService : IBannerConfigurationService
    {
        private readonly ILogger<BannerConfigurationService> _logger;
        private readonly IBannerConfigurationRepository _bannnerconfigrepository;
        private readonly IBannerTextRepository _bannertextrepository;

        public BannerConfigurationService(
            ILogger<BannerConfigurationService> logger,
            IBannerConfigurationRepository repository,
            IBannerTextRepository bannertextrepository)
        {
            _logger = logger;
            _bannnerconfigrepository = repository;
            _bannertextrepository = bannertextrepository;
        }

        public async Task<ServiceResult> GetLatestBannersAsync(string? clientBannerId)
        {
            try
            {
                var latestBanner = await _bannnerconfigrepository.GetLatestBannerAsync();
                _logger.LogInformation("Banner Id: ",latestBanner.Id.ToString());
                var result = new GetLatestBannersResponseDTO();

                if (latestBanner == null)
                {
                    result = new GetLatestBannersResponseDTO
                    {
                        LatestBannerId = string.Empty,
                        Banners = null
                    };
                    return new ServiceResult(
                     false,
                     "Failed to fetch latest banners",
                     null
                    );
                }

                _logger.LogInformation("compare ids:{0} {1}", clientBannerId, latestBanner.Uid);


                if (string.Equals(clientBannerId, latestBanner.Uid, StringComparison.OrdinalIgnoreCase))
                {
                    result = new GetLatestBannersResponseDTO
                    {
                        LatestBannerId = clientBannerId,
                        Banners = null
                    };
                    return new ServiceResult(true, "Get Latest Banners List Success", result);
                }

                var banners = JsonConvert.DeserializeObject<List<ImageData>>(latestBanner.Value);

                result = new GetLatestBannersResponseDTO
                {
                    LatestBannerId = latestBanner.Uid,
                    Banners = banners
                };
                return new ServiceResult(true, "Get Latest Banners List Success", result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching latest banners");

                return new ServiceResult(
                    false,
                    "Failed to fetch latest banners",
                    null
                );
            }
        }

        public async Task<ServiceResult> AddBannerAsync(AddBannerRequestDTO request)
        {
            try
            {
                var banner = new BannerText
                {
                    Uid = Guid.NewGuid().ToString(),
                    Name = request.Name,
                    Value = JsonConvert.SerializeObject(request.Banners),
                    CreatedBy = request.CreatedBy,
                    CreatedDate = DateTime.UtcNow,
                    UpdatedDate = DateTime.UtcNow
                };

                await _bannertextrepository.AddBannerAsync(banner);

                return new ServiceResult(true, "Banner added successfully", banner.Uid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddBannerAsync failed");
                return new ServiceResult(false, "Failed to add banner", null);
            }
        }

        public async Task<ServiceResult> UpdateBannerAsync(UpdateBannerRequestDTO request)
        {
            try
            {
                var banner = new BannerText
                {
                    Id = request.Id,
                    Name = request.Name,
                    Uid = Guid.NewGuid().ToString(),
                    Value = JsonConvert.SerializeObject(request.BannerTexts),
                    CreatedBy=request.UpdatedBy,
                    UpdatedBy = request.UpdatedBy
                };

                var updated = await _bannertextrepository.UpdateBannerAsync(banner);

                if (updated == null)
                    return new ServiceResult(false, "Banner not found", null);

                return new ServiceResult(true, "Banner updated successfully", updated.Uid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateBannerAsync failed");
                return new ServiceResult(false, "Failed to update banner", null);
            }
        }

        public async Task<ServiceResult> GetLatestBannerTextsAsync(string? clientBannerTextId, bool isArabic)
        {
            try
            {
                var latestBannerText = await _bannertextrepository.GetLatestBannerTextAsync();

                if (latestBannerText == null)
                {
                    return new ServiceResult(
                        false,
                        isArabic ? "فشل في جلب نصوص الشعار الأخيرة" : "Failed to fetch latest banner texts",
                        null);
                }

                if (string.Equals(clientBannerTextId, latestBannerText.Uid, StringComparison.OrdinalIgnoreCase))
                {
                    return new ServiceResult(
                        true,
                        isArabic ? "تم جلب أحدث نصوص الشعار بنجاح" : "Get Latest Banner Texts Success",
                        new GetLatestBannerTextsResponseDTO
                        {
                            LatestBannerTextId = clientBannerTextId,
                            BannerTexts = null
                        });
                }

                var bannerTexts =
                    JsonConvert.DeserializeObject<List<BannerTextData>>(latestBannerText.Value);

                var result = new GetLatestBannerTextsResponseDTO
                {
                    LatestBannerTextId = latestBannerText.Uid,
                    BannerTexts = bannerTexts
                };

                return new ServiceResult(
                    true,
                    isArabic ? "تم جلب أحدث نصوص الشعار بنجاح" : "Get Latest Banner Texts Success",
                    result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching latest banner texts");

                return new ServiceResult(
                    false,
                    isArabic ? "فشل في جلب نصوص الشعار الأخيرة" : "Failed to fetch latest banner texts",
                    null);
            }
        }

    }

}
