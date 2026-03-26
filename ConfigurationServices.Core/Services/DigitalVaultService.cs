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
    public class DigitalVaultService:IDigitalVaultService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DigitalVaultService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ServiceResult> GetDigitalVaultConfigAsync()
        {
            var smsindb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("DIGITAL_VAULT");

            var smsDto = JsonConvert.DeserializeObject<DigitalVaultConfigDTO>(smsindb.ConfigValue);

            if (smsindb != null)
            {
                return new ServiceResult(true, "Get DigitalVault Config successfull", smsDto);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DigitalVault Config");
            }
        }
    }
}
