using ConfigurationServices.Core.Domain.Services.Communication;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IIntegrationService
    {
        public Task<ServiceResult> GetSMSConfigAsync();
        public Task<ServiceResult> GetPaymentConfigAsync();
    }
}
