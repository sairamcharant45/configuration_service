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
    public class IntegrationService:IIntegrationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public IntegrationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ServiceResult> GetSMSConfigAsync()
        {
            var smsindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("SMS");

            var smsDto = JsonConvert.DeserializeObject<SMSConfigDTO>(smsindb.ConfigValue);

            if (smsindb != null)
            {
                return new ServiceResult(true, "Get SMS Config successfull", smsDto);
            }
            else
            {
                return new ServiceResult(false, "Failed to get SMS Config");
            }
        }

        public async Task<ServiceResult> GetPaymentConfigAsync()
        {
            var paymentConfigindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("PAYMENT");

            var PaymentConfigDto = JsonConvert.DeserializeObject<PaymentConfigDTO>(paymentConfigindb.ConfigValue);

            if (PaymentConfigDto != null)
            {
                return new ServiceResult(true, "Get Payment Config successfull", PaymentConfigDto);
            }
            else
            {
                return new ServiceResult(false, "Failed to get Payment Config");
            }
        }
    }
}
