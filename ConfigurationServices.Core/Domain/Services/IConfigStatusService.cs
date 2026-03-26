using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IConfigStatusService
    {
        public Task<ServiceResult> UpdateStatus(string configName, bool status, string UpdatedBy);
        public Task<ConfigStatusDTO> GetConfigStatusDTO();
        public Task<ServiceResult> UpdateAll();
    }
}
