using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface ISMTPService
    {
        public Task<ServiceResult> GetSMTPSettingsAsync();
        //public Task<ServiceResult> UpdateSMTPSettingsAsync(UpdateConfigDTO newSMTP);
        public Task<ServiceResult> UpdateSMTPSettingsAsync(string newSMTP);

        public Task<ServiceResult> GetSMTPConfigAsync();
    }
}