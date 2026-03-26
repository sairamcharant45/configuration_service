using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class OnboardingMethodsRepository : GenericRepository<OnboardingMethod, configurationsContext>,
        IOnboardingMethodsRepository
    {
        private readonly ILogger _logger;
        public OnboardingMethodsRepository(configurationsContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }

        public async Task<List<OnboardingMethod>> GetOnboardingMethodsListAsync()
        {
            try
            {
                return await Context.OnboardingMethods.ToListAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }

        public async Task<OnboardingMethod> GetOnboardingMethodByNameAsync(string methodName)
        {
            try
            {
                return await Context.OnboardingMethods.FirstOrDefaultAsync(d => d.Name == methodName);
            }
            catch (Exception error)
            {
                return null;
            }
        }

        public async Task<OnboardingMethod> GetOnboardingMethodByIdAsync(int id)
        {
            try
            {
                return await Context.OnboardingMethods.FirstOrDefaultAsync(d => d.Id == id);
            }
            catch (Exception error)
            {
                return null;
            }
        }

        //public async Task<bool> UpdateOnboardingMethodDetailsByNameAsync(OnboardingMethod config)
        //{
        //    try
        //    {
        //        var dbData = await Context.OnboardingMethods.FirstOrDefaultAsync(d => d.Name == config.Name);

        //        if (dbData != null)
        //        {
        //            dbData.Loa = config.Loa;
        //            dbData.MethodId = config.MethodId;
        //            dbData.Nfcsupported = config.Nfcsupported;
        //            dbData.CaptureIdImage = config.CaptureIdImage;
        //            dbData.ApplicableStakeHolder = config.ApplicableStakeHolder;
        //            dbData.DataCapturingMethods = config.DataCapturingMethods;
        //            dbData.UpdatedBy = config.UpdatedBy;
        //            dbData.UpdatedTime = DateTime.Now;
        //            Context.SaveChanges();
        //            return true;
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception error)
        //    {
        //        _logger.LogError("Update OnboardingMethodDetailsByName Exception::Database exception: {0}", error);
        //        return false;
        //    }
        //}
    }
}
