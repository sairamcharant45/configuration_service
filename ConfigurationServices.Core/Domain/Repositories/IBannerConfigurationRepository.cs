using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.DTOs;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IBannerConfigurationRepository
    {
        Task<Banner?> GetLatestBannerAsync();
        Task<Banner> AddBannerAsync(Banner banner);
        Task<Banner?> UpdateBannerAsync(Banner banner);
    }

}
