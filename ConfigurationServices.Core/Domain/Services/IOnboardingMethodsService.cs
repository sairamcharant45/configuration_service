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
    public interface IOnboardingMethodsService
    {
        public Task<ServiceResult> CreateOnboardingMethod(OnboardingMethodDTO data);
        public Task<ServiceResult> GetOnboardingMethodsListAsync();
        public Task<ServiceResult> GetOnboardingMethodByNameAsync(string methodName);
        public Task<ServiceResult> GetOnboardingMethodByIdAsync(int id);
        public Task<ServiceResult> UpdateOnboardingMethodDetailsByIdAsync(OnboardingMethodDTO updateConfigDTO);
    }
}
