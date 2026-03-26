using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IAppConfigurationService
    {
        public Task<ServiceResult> GetAppConfigList();
        public Task<ServiceResult> UpdateAppConfig(AppConfig configData);
        public Task<ServiceResult> CreateAppConfig(AppConfig configData);
        public Task<ServiceResult> GetAppConfigById(int Id);

    }
}
