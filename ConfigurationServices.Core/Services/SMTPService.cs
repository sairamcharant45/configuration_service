using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Newtonsoft.Json;

namespace ConfigurationServices.Core.Services
{
    public class SMTPService : ISMTPService
    {
        private readonly IUnitOfWork _unitOfWork;

        public SMTPService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetSMTPSettingsAsync()
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("SMTP");
            if(smtpindb != null)
            {
                return new ServiceResult(true, "Get SMTPSettings successfull", smtpindb);
            }
            else
            {
                return new ServiceResult(false, "Failed to get SMTP Settings");
            }
        }

        public async Task<ServiceResult> GetSMTPConfigAsync()
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("SMTP");

            var smtpDto = JsonConvert.DeserializeObject<SMTPConfigDTO>(smtpindb.ConfigValue);

            if (smtpindb != null)
            {
                return new ServiceResult(true, "Get SMTP Data successfull", smtpDto);
            }
            else
            {
                return new ServiceResult(false, "Failed to get SMTP Data");
            }
        }
        public async Task<ServiceResult> UpdateSMTPSettingsAsync(string newSMTP)
        {
            var smtpindb = await _unitOfWork.MobileAppConfiguration.UpdateSMTPConfigAsync(newSMTP);
            if (smtpindb == true)
            {
                return new ServiceResult(true, "SMTPSettings updated successfully", smtpindb);
            }
            else
            {
                return new ServiceResult(false, "Failed to update SMTP Settings");
            }
        }

    }
}
