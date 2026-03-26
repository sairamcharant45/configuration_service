using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IFCMService
    {
        public Task<ServiceResult> GetFCMSettingsAsync();
        //public Task<ServiceResult> UpdateFCMSettingsAsync(UpdateConfigDTO newSMTP);
        public Task<ServiceResult> UpdateFCMSettingsAsync(string newSMTP);
        public Task<ServiceResult> GetFCMConfigAsync();
    }
}
