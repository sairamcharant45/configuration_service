using ConfigurationServices.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IOnboardingMethodsRepository: IGenericRepository<OnboardingMethod>
    {
        public Task<List<OnboardingMethod>> GetOnboardingMethodsListAsync();
        public Task<OnboardingMethod> GetOnboardingMethodByNameAsync(string methodName);
        public Task<OnboardingMethod> GetOnboardingMethodByIdAsync(int id);
    }
}
