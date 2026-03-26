using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class MobileAppConfigurationService : IMobileAppConfigurationService
    {
        private readonly ILogger<MobileAppConfigurationService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public MobileAppConfigurationService(ILogger<MobileAppConfigurationService> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetConfigByName(string name)
        {
            var config = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync(name);
            if (config == null)
            {
                return new ServiceResult(false, "Failed to get Configuration", null);
            }
            return new ServiceResult(true, "Get Config Success", config);
        }

        public async Task<ServiceResult> UpdateConfigByName(UpdateConfigDTO updateConfigDTO)
        {
            try
            {
                var config = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync(updateConfigDTO.name);

                if (config == null)
                {
                    return new ServiceResult(false, "Failed to get Configuration", null);
                }
                config.ConfigValue = updateConfigDTO.value;

                config.UpdatedBy = updateConfigDTO.updatedBy;

                config.UpdatedDate = DateTime.Now;

                _unitOfWork.MobileAppConfiguration.Update(config);

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "Update Config Success", config);
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, ex.Message);
            }
        }


        public async Task<IEnumerable<GeneralConfig>> GetMobileAppConfigList()
        {
            _logger.LogInformation("Get List Started");
            try
            {
                var configList = await _unitOfWork.MobileAppConfiguration.GetMobileConfigListAsync();

                return configList;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex.ToString());
                _logger.LogInformation(ex.ToString());
            }
            _logger.LogInformation("Get List Completed");
            return null;
        }

        public async Task<ServiceResult> GetMobileAppConfigListByName(string configName)
        {
            var configList = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync(configName);

            if (configList == null)
            {
                return new ServiceResult(false, "Failed to get MobileAppConfigListByName");
            }
            return new ServiceResult(true, "GetMobileAppConfigListByName successfull", configList);
        }

        public async Task<ServiceResult> UpdateMobileConfig(MobileAppConfigurationUpdateDTO configData)
        {
            try
            {
                var generalConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("GENERAL_CONFIG");
                var generalConfigString = JsonConvert.SerializeObject(configData.GeneralConfig);

                var urlConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("APP_URLS");
                var urlConfigString = JsonConvert.SerializeObject(configData.AppUrls);

                var splashscreenConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("SPLASH_SCREENS");
                var splashscreenConfigString = JsonConvert.SerializeObject(configData.SplashScreens);

                var bannerConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("BANNERS");
                var bannerConfigString = JsonConvert.SerializeObject(configData.Banners);

                generalConfig.ConfigValue = generalConfigString;

                urlConfig.ConfigValue = urlConfigString;

                splashscreenConfig.ConfigValue = splashscreenConfigString;

                bannerConfig.ConfigValue = bannerConfigString;

                _unitOfWork.MobileAppConfiguration.Update(generalConfig);
                _unitOfWork.MobileAppConfiguration.Update(urlConfig);
                _unitOfWork.MobileAppConfiguration.Update(splashscreenConfig);
                _unitOfWork.MobileAppConfiguration.Update(bannerConfig);
                await _unitOfWork.SaveAsync();
            }
            catch (Exception ex)
            {
                return null;
            }

            return null;
        }

        public async Task<ServiceResult> UpdateGeneralConfig(GeneralConfiguration configData)
        {
            try
            {
                var generalConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("GENERAL_CONFIG");
                var generalConfigString = JsonConvert.SerializeObject(configData);
                generalConfig.ConfigValue = generalConfigString;
                _unitOfWork.MobileAppConfiguration.Update(generalConfig);
                await _unitOfWork.SaveAsync();
                return new ServiceResult(true, "General Config Updated Successfully");
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, "Failed to Update General Config");
            }

        }

        public async Task<ServiceResult> UpdateBannerConfig(List<ImageData> configData)
        {
            try
            {
                var generalConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("BANNERS");
                var generalConfigString = JsonConvert.SerializeObject(configData);
                generalConfig.ConfigValue = generalConfigString;
                _unitOfWork.MobileAppConfiguration.Update(generalConfig);
                await _unitOfWork.SaveAsync();
                return new ServiceResult(true, "Banners Updated Successfully");
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, "Failed to Update Banners");
            }

        }

        public async Task<ServiceResult> UpdateAppUrlConfig(List<UrlObject> configData)
        {
            try
            {
                var generalConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("APP_URLS");

                var generalConfigString = JsonConvert.SerializeObject(configData);

                generalConfig.ConfigValue = generalConfigString;

                _unitOfWork.MobileAppConfiguration.Update(generalConfig);

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "App Urls Updated Successfully");
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, "Failed to Update App Urls");
            }

        }

        public async Task<ServiceResult> UpdateSplashScreenConfig(List<ImageData> configData)
        {
            try
            {
                var generalConfig = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("SPLASH_SCREENS");
                var generalConfigString = JsonConvert.SerializeObject(configData);
                generalConfig.ConfigValue = generalConfigString;
                _unitOfWork.MobileAppConfiguration.Update(generalConfig);
                await _unitOfWork.SaveAsync();
                return new ServiceResult(true, "Splash Screens Updated Successfully");
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, "Failed to Update Config");
            }

        }
    }
}
