using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class RAConfigurationService:IRAConfigurationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RAConfigurationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ServiceResult> GetDigitalOnboardingConfigAsync()
        {
            var digitalOnboardingConfigindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("DIGITAL_ONBOARDING");

            var digitalOnboardingConfig = JsonConvert.DeserializeObject<DigitalOnboardingConfigDTO>(digitalOnboardingConfigindb.ConfigValue);

            if (digitalOnboardingConfig != null)
            {
                return new ServiceResult(true, "Get Digital Onboarding Config successfull", digitalOnboardingConfig);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DigitalOnboarding Config");
            }
        }
        public async Task<ServiceResult> GetSubscriberGeneralConfigAsync()
        {
            var subscriberGeneralConfigindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("SUBSCRIBER_GENERAL_SETTINGS");

            var subscriberGeneralConfig = JsonConvert.DeserializeObject<SubscriberGeneralConfigDTO>(subscriberGeneralConfigindb.ConfigValue);

            if (subscriberGeneralConfig != null)
            {
                return new ServiceResult(true, "Get Subscriber General Config successfull", subscriberGeneralConfig);
            }
            else
            {
                return new ServiceResult(false, "Failed to get Subscriber General Config");
            }
        }
        public async Task<ServiceResult> GetCertificateConfigAsync()
        {
            var certificateConfigindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("CERTIFICATE_CONFIGURATIONS");

            var certificateConfig = JsonConvert.DeserializeObject<CertificateConfigDTO>(certificateConfigindb.ConfigValue);

            if (certificateConfig != null)
            {
                return new ServiceResult(true, "Get Certificate Config successfull", certificateConfig);
            }
            else
            {
                return new ServiceResult(false, "Failed to get Certificate Config");
            }
        }
    }
}
