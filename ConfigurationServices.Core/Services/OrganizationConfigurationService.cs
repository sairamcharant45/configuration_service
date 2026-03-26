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
    public class OrganizationConfigurationService : IOrganizationConfigurationService
    {
        private readonly IUnitOfWork _unitOfWork;
        public OrganizationConfigurationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ServiceResult> GetOrganizationConfigAsync()
        {
            var organizationConfiginDb = await _unitOfWork.MobileAppConfiguration.GetConfigByNameAsync("ORGANIZATION_CONFIGURATIONS");

            var organizationConfigDto = JsonConvert.DeserializeObject<OrganizationConfigDTO>(organizationConfiginDb.ConfigValue);

            if (organizationConfigDto != null)
            {
                return new ServiceResult(true, "Get Organization Config successfull", organizationConfigDto);
            }
            else
            {
                return new ServiceResult(false, "Failed to get Organization Config");
            }
        }
    }
}
