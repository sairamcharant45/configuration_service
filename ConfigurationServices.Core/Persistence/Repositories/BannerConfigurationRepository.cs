using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.DTOs;
using ConfigurationServices.Core.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class BannerConfigurationRepository
    : GenericRepository<Banner, configurationsContext>,
      IBannerConfigurationRepository
    {
        private readonly configurationsContext _context;
        private readonly ILogger _logger;
        public BannerConfigurationRepository(
            configurationsContext context,
            ILogger logger) : base(context, logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Banner?> GetLatestBannerAsync()
        {
            try
            {
                return await _context.Banners
                .OrderByDescending(b => b.CreatedDate)
                .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                return null;
            }

        }
        public async Task<Banner> AddBannerAsync(Banner banner)
        {
            _context.Banners.Add(banner);
            await _context.SaveChangesAsync();
            return banner;
        }

        public async Task<Banner?> UpdateBannerAsync(Banner banner)
        {
            var existing = await _context.Banners
                .FirstOrDefaultAsync(b => b.Id == banner.Id);

            if (existing == null)
                return null;

            existing.Name = banner.Name;
            existing.Value = banner.Value;
            existing.Uid = banner.Uid;
            existing.UpdatedBy = banner.UpdatedBy;
            existing.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
    }
}
