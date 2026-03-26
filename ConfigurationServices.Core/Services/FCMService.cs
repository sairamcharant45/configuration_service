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
    public class FCMService : IFCMService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FCMService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetFCMSettingsAsync()
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("FCM");
            if (smtpindb != null)
            {
                return new ServiceResult(true, "Get FCMSettings successfull", smtpindb);
            }
            else
            {
                return new ServiceResult(false, "Failed to get FCM Settings");
            }
        }
        public async Task<ServiceResult> GetFCMConfigAsync()
        {
            var fcminDb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("FCM");

            var fcmDTO = JsonConvert.DeserializeObject<FcmConfigDTO>(fcminDb.ConfigValue);

            var fcmValue = fcmDTO.Value;

            var res = JsonConvert.DeserializeObject<FcmValueDTO>(fcmValue);

            if (res != null)
            {
                return new ServiceResult(true, "Get FCM Config successfull", res);
            }
            else
            {
                return new ServiceResult(false, "Failed to get FCM Config");
            }
        }

        //public async Task<ServiceResult> UpdateFCMSettingsAsync(UpdateConfigDTO newSMTP)
        //{
        //    var smtpindb = await _unitOfWork.MobileAppConfiguration.UpdateFCMConfigAsync(newSMTP);
        //    if (smtpindb == true)
        //    {
        //        return new ServiceResult(true, "SMTPSettings updated successfully", smtpindb);
        //    }
        //    else
        //    {
        //        return new ServiceResult(false, "Failed to update SMTP Settings");
        //    }
        //}
        public async Task<ServiceResult> UpdateFCMSettingsAsync(string newSMTP)
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.UpdateFCMConfigAsync(newSMTP);
            if (smtpindb == true)
            {
                return new ServiceResult(true, "FCMSettings updated successfully", smtpindb);
            }
            else
            {
                return new ServiceResult(false, "Failed to update FCM Settings");
            }
        }

    }
}
