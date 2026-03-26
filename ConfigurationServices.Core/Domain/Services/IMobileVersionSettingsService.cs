using ConfigurationServices.Core.Domain.Services.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IMobileVersionSettingsService
    {
        public Task<ServiceResult> GetMobileVersionSettingsAsync();
        public Task<ServiceResult> UpdateMobileVersionSettingsAsync(string newMobileVersionSettings);
    }
}
