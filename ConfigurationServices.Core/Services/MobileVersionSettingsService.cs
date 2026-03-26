using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class MobileVersionSettingsService: IMobileVersionSettingsService
    {
        private readonly IUnitOfWork _unitOfWork;
        public MobileVersionSettingsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetMobileVersionSettingsAsync()
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("MobileVersionSettings");
            if (smtpindb != null)
            {
                return new ServiceResult(true, "Get Mobile Version Settings successfull", smtpindb);
            }
            else
            {
                return new ServiceResult(false, "Failed to get Mobile Version Settings");
            }
        }
        public async Task<ServiceResult> UpdateMobileVersionSettingsAsync(string newMobileVersionSettings)
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.UpdateMobileVersionSettingsAsync(newMobileVersionSettings);
            if (smtpindb == true)
            {
                return new ServiceResult(true, "Mobile Version Settings updated successfully", smtpindb);
            }
            else
            {
                return new ServiceResult(false, "Failed to update Mobile Version Settings");
            }
        }
    }
}
