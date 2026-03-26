using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IMobileAppConfigurationService
    {
        public Task<IEnumerable<GeneralConfig>> GetMobileAppConfigList();
        //public Task<ServiceResult> CreateMobileAppConfig(ConfigDataDTO configData);
        public Task<ServiceResult> UpdateMobileConfig(MobileAppConfigurationUpdateDTO configData);
        public Task<ServiceResult> UpdateGeneralConfig(GeneralConfiguration configData);
        public Task<ServiceResult> UpdateBannerConfig(List<ImageData> configData);
        public Task<ServiceResult> UpdateAppUrlConfig(List<UrlObject> configData);
        public Task<ServiceResult> UpdateSplashScreenConfig(List<ImageData> configData);
        public Task<ServiceResult> GetConfigByName(string name);
        public Task<ServiceResult> GetMobileAppConfigListByName(string configName);
        public Task<ServiceResult> UpdateConfigByName(UpdateConfigDTO updateConfigDTO);
        
    }
}
