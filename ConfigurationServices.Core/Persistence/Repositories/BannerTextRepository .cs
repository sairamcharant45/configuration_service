using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class BannerTextRepository : IBannerTextRepository
    {
        private readonly configurationsContext _context;
        private readonly ILogger<BannerTextRepository> _logger;

        public BannerTextRepository(
            configurationsContext context,
            ILogger<BannerTextRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<BannerText?> GetLatestBannerTextAsync()
        {
            try
            {
                return await _context.BannerTexts
                    .OrderByDescending(b => b.CreatedDate)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Latest Banner Texts::Database exception");
                return null;
            }
        }

        public async Task<BannerText> AddBannerAsync(BannerText banner)
        {
            _context.BannerTexts.Add(banner);
            await _context.SaveChangesAsync();
            return banner;
        }

        public async Task<BannerText?> UpdateBannerAsync(BannerText banner)
        {
            var existing = await _context.BannerTexts
                .FirstOrDefaultAsync(b => b.Id == banner.Id);

            if (existing == null)
                return null;

            existing.Name = banner.Name;
            existing.Value = banner.Value;
            existing.Uid = banner.Uid;
            existing.UpdatedBy = banner.UpdatedBy;
            existing.CreatedBy = banner.CreatedBy;
            existing.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
    }

}
