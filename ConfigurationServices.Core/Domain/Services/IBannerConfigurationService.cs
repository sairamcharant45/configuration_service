using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IBannerConfigurationService
    {
        Task<ServiceResult> GetLatestBannersAsync(string? clientBannerId);

        Task<ServiceResult> AddBannerAsync(AddBannerRequestDTO request);
        Task<ServiceResult> UpdateBannerAsync(UpdateBannerRequestDTO request);

        Task<ServiceResult> GetLatestBannerTextsAsync(string? clientBannerTextId, bool isArabic);
    }
}
