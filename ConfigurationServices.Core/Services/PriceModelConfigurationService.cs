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
    public class PriceModelConfigurationService : IPriceModelConfigurationService
    {
        private readonly IUnitOfWork _unitOfWork;
        public PriceModelConfigurationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetPriceModelConfigAsync()
        {
            var priceModelConfiginDb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("PRICE_MODAL_CONFIGURATIONS");

            var priceModelDto = JsonConvert.DeserializeObject<PriceModelConfigDTO>(priceModelConfiginDb.ConfigValue);

            if (priceModelDto != null)
            {
                return new ServiceResult(true, "Get PriceModel Config successfull", priceModelDto);
            }
            else
            {
                return new ServiceResult(false, "Failed to get PriceModel Config");
            }
        }
    }
}
