using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class ConfigStatusService:IConfigStatusService
    {
        private readonly ILogger<ConfigStatusService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public ConfigStatusService(ILogger<ConfigStatusService> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<ConfigStatusDTO> GetConfigStatusDTO()
        {
            var configStatusList=await _unitOfWork.ConfigStatus.GetAllAsync();

            var configStatusDTO = new ConfigStatusDTO();

            foreach (var item in configStatusList)
            {
                if (item.ConfigName == "GENERAL_CONFIG")
                {
                    configStatusDTO.GeneralConfigUpdate = (bool)item.ConfigUpdate;
                }
                if (item.ConfigName == "APP_URLS")
                {
                    configStatusDTO.AppUrlConfigUpdate = (bool)item.ConfigUpdate;
                }
                if (item.ConfigName == "SPLASH_SCREENS")
                {
                    configStatusDTO.SplashScreensConfigUpdate = (bool)item.ConfigUpdate;
                }
                if (item.ConfigName == "BANNERS")
                {
                    configStatusDTO.BannersConfigUpdate = (bool)item.ConfigUpdate;
                }
            }

            return configStatusDTO;
        }

        public async Task<ServiceResult> UpdateAll()
        {
            try
            {
                var configStatusList = await _unitOfWork.ConfigStatus.GetAllAsync();

                foreach (var config in configStatusList)
                {
                    config.ConfigUpdate = false;

                    config.UpdatedDate = DateTime.Now;

                    _unitOfWork.ConfigStatus.Update(config);
                }

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "Status Updated Successfully");

            }
            catch (Exception ex)
            {
                return new ServiceResult(false, "Failed to Update Status");
            }
            
        }

        public async Task<ServiceResult> UpdateStatus(string configName, bool status, string UpdatedBy)
        {
            try
            {
                var config = await _unitOfWork.ConfigStatus.GetConfigByNameAsync(configName);

                if (config == null)
                {
                    return new ServiceResult(false, "Failed to get Configuration", null);
                }
                config.ConfigUpdate = status;

                config.UpdatedBy = UpdatedBy;

                config.UpdatedDate = DateTime.Now;

                _unitOfWork.ConfigStatus.Update(config);

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "Update Config Success", config);
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, ex.Message);
            }
        }
    }
}
