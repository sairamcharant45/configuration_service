using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Persistence.Repositories
{
    public class AppConfigurationRepository:GenericRepository<AppConfig, configurationsContext>,
        IAppConfigurationRepository
    {
        private readonly ILogger _logger;
        public AppConfigurationRepository(configurationsContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
        public async Task<IEnumerable<AppConfig>> GetAppConfigListAsync()
        {
            try
            {
                return await Context.AppConfigs.ToListAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }
    }
}
