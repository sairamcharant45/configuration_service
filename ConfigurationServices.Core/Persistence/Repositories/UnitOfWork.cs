using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly configurationsContext _configurationContext;
        private readonly ILogger _logger;
        private IMobileAppConfigurationRepository _mobileAppConfiguration;
        private IAppConfigurationRepository _appConfiguration;
        private IDatabaseConfigRepository _databaseConfig;
        private IConfigStatusRepository _configStatus;
        private IFieldOptionsRepository _fieldOptions;
        private IOnboardingMethodsRepository _onboardingMethods;
        private IBannerConfigurationRepository _bannersConfiguration;

        public UnitOfWork(configurationsContext configurationsContext, ILogger Logger)
        {
            _configurationContext = configurationsContext;
            _logger = Logger;
        }
        public IMobileAppConfigurationRepository MobileAppConfiguration
        {
            get { return _mobileAppConfiguration = _mobileAppConfiguration ?? new MobileAppConfigurationRepository(_configurationContext, _logger); }
        }

        public IBannerConfigurationRepository BannerConfiguration
        {
            get { return _bannersConfiguration = _bannersConfiguration ?? new BannerConfigurationRepository(_configurationContext, _logger); }
        }
        public IAppConfigurationRepository AppConfiguration
        {
            get { return _appConfiguration = _appConfiguration ?? new AppConfigurationRepository(_configurationContext, _logger); }
        }
        public IDatabaseConfigRepository DatabaseConfiguration
        {
            get { return _databaseConfig = _databaseConfig ?? new DatabaseConfigRepository(_configurationContext, _logger); }
        }
        public IConfigStatusRepository ConfigStatus
        {
            get { return _configStatus = _configStatus ?? new ConfigStatusRepository(_configurationContext, _logger); }
        }
        public IFieldOptionsRepository FieldOptions
        {
            get { return _fieldOptions = _fieldOptions ?? new FieldOptionsRepository(_configurationContext, _logger); }
        }
        public IOnboardingMethodsRepository OnboardingMethods
        {
            get { return _onboardingMethods = _onboardingMethods ?? new OnboardingMethodsRepository(_configurationContext, _logger); }
        }
        public async Task<int> SaveAsync()
        {
            return await _configurationContext.SaveChangesAsync();
        }

        public void DisableDetectChanges()
        {
            _configurationContext.ChangeTracker.AutoDetectChangesEnabled = false;
            return;
        }

        public void EnableDetectChanges()
        {
            _configurationContext.ChangeTracker.AutoDetectChangesEnabled = true;
            return;
        }
        public int Save()
        {
            return _configurationContext.SaveChanges();
        }
    }
}
