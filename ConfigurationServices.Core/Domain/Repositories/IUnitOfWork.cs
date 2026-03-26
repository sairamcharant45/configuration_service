using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IUnitOfWork
    {
        IMobileAppConfigurationRepository MobileAppConfiguration {  get; }
        IAppConfigurationRepository AppConfiguration { get; }
        IDatabaseConfigRepository DatabaseConfiguration { get; }
        IConfigStatusRepository ConfigStatus { get; }
        IFieldOptionsRepository FieldOptions {  get; }

        IOnboardingMethodsRepository OnboardingMethods { get; }
        IBannerConfigurationRepository BannerConfiguration { get; }
        Task<int> SaveAsync();

        void DisableDetectChanges();

        void EnableDetectChanges();

        int Save();
    }
}
