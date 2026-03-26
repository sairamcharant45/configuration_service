using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IMobileAppConfigurationRepository : IGenericRepository<GeneralConfig>
    {
        public Task<IEnumerable<GeneralConfig>> GetMobileConfigListAsync();
        public Task<bool> CreateMobileConfigAsync(GeneralConfig configData);
        public Task<bool> UpdateMobileConfigAsync(GeneralConfig configData);
        public Task<bool> FindAsync(string configName);
        public Task<GeneralConfig> GetConfigByNameAsync(string configName);
        //public Task<bool> UpdateSMTPConfigAsync(UpdateConfigDTO configData);
        public Task<bool> UpdateSMTPConfigAsync(string configData);
        //public Task<bool> UpdateFCMConfigAsync(UpdateConfigDTO configData);
        public Task<bool> UpdateFCMConfigAsync(string configData);
        public Task<bool> UpdateMobileVersionSettingsAsync(string configData);
    }
}
