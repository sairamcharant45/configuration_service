using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationServices.Core.Domain.Models;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IBannerTextRepository
    {
        Task<BannerText?> GetLatestBannerTextAsync();
        Task<BannerText> AddBannerAsync(BannerText banner);
        Task<BannerText?> UpdateBannerAsync(BannerText banner);
    }
}
