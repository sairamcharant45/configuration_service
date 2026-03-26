using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NLog.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class MobileAppConfigurationRepository : GenericRepository<GeneralConfig, configurationsContext>,
        IMobileAppConfigurationRepository
    {
        //private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;
        public MobileAppConfigurationRepository(configurationsContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
        public async Task<IEnumerable<GeneralConfig>> GetMobileConfigListAsync()
        {
            try
            {
                _logger.LogError("Get MobileAppConfigList Repository Exception::Database exception:");
                return await Context.GeneralConfigs.ToListAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }
        public async Task<bool> CreateMobileConfigAsync(GeneralConfig configData)
        {
            try
            {
                await Context.GeneralConfigs.AddAsync(configData);
                await Context.SaveChangesAsync();
                return true;
            }
            catch (Exception error)
            {
                return false;
            }
        }

        public async Task<bool> UpdateMobileConfigAsync(GeneralConfig configData)
        {
            try
            {
                Context.GeneralConfigs.Update(configData);
                await Context.SaveChangesAsync();
                return true;
            }
            catch (Exception error)
            {
                return false;
            }
        }

        public async Task<GeneralConfig> GetConfigByNameAsync(string configName)
        {
            try
            {
                return await Context.GeneralConfigs.Where(u => u.ConfigName == configName).FirstOrDefaultAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }
        public async Task<bool> FindAsync(string configName)
        {
            try
            {
                return await Context.GeneralConfigs.AnyAsync(c => c.ConfigName == configName);
            }
            catch (Exception error)
            {
                return false;
            }
        }
        public async Task<bool> UpdateSMTPConfigAsync(string configData)
        {
            try
            {
                var smtpConfig = await Context.GeneralConfigs.FirstOrDefaultAsync(c => c.ConfigName == "SMTP");

                if (smtpConfig != null)
                {
                    smtpConfig.ConfigValue = configData;
                    smtpConfig.UpdatedBy = "Human";
                    smtpConfig.UpdatedDate = DateTime.Now;
                    await Context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception error)
            {
                return false;
            }
        }

        public async Task<bool> UpdateFCMConfigAsync(string configData)
        {
            try
            {
                var fcmConfig = await Context.GeneralConfigs.FirstOrDefaultAsync(c => c.ConfigName == "FCM");

                if (fcmConfig != null)
                {
                    fcmConfig.ConfigValue = configData;
                    fcmConfig.UpdatedBy = "system";
                    fcmConfig.UpdatedDate = DateTime.Now;
                    await Context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception error)
            {
                return false;
            }
        }

        public async Task<bool> UpdateMobileVersionSettingsAsync(string configData)
        {
            try
            {
                var fcmConfig = await Context.GeneralConfigs.FirstOrDefaultAsync(c => c.ConfigName == "MobileVersionSettings");

                if (fcmConfig != null)
                {
                    fcmConfig.ConfigValue = configData;
                    fcmConfig.UpdatedBy = "system";
                    fcmConfig.UpdatedDate = DateTime.Now;
                    await Context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception error)
            {
                return false;
            }
        }
    }
}
