using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class AppConfigurationService:IAppConfigurationService
    {
        private readonly ILogger<AppConfigurationService> _logger;
        private readonly IUnitOfWork _unitOfWork;
        public AppConfigurationService(ILogger<AppConfigurationService> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }
        public async Task<ServiceResult> GetAppConfigList()
        {
            try
            {
                var configList = await _unitOfWork.AppConfiguration.GetAppConfigListAsync();
                if(configList == null)
                {
                    return new ServiceResult(false, "Failed to get List");
                }
                return new ServiceResult(true, "Successfully received MobileAppVersionConfig List", configList);
            }
            catch(Exception ex)
            {
                return new ServiceResult(false, "Failed to receive MobileAppVersionConfig data");
            }
            
        }
        public async Task<ServiceResult> UpdateAppConfig(AppConfig configData)
        {
            try
            {
                _unitOfWork.AppConfiguration.Update(configData);

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "MobileAppVersionConfig Updated Successfully");
            }
            catch(Exception ex)
            {
                return new ServiceResult(false, "Failed to Update MobileAppVersionConfig");
            }
           
        }
        public async Task<ServiceResult> CreateAppConfig(AppConfig configData)
        {
            try
            {
                await _unitOfWork.AppConfiguration.AddAsync(configData);

                await _unitOfWork.SaveAsync();

                return new ServiceResult(true, "MobileAppVersionConfig Created Successfully");
            }
            catch(Exception ex)
            {
                return new ServiceResult(true, "Failed to Create MobileAppVersionConfig");
            }
        }
        public async Task<ServiceResult> GetAppConfigById(int Id)
        {
            try
            {
                var result = await _unitOfWork.AppConfiguration.GetByIdAsync(Id);
                if(result == null)
                {
                    return new ServiceResult(false, "Failed to get MobileAppVersionConfig Data");
                }
                return new ServiceResult(true, "Get MobileAppVersionConfig Success", result);
            }
            catch(Exception ex)
            {
                return new ServiceResult(false, ex.Message);
            }
        }
    }
}
