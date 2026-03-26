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
    public class ConfigStatusRepository:GenericRepository<ConfigStatus, configurationsContext>,
        IConfigStatusRepository
    {
        private readonly ILogger _logger;
        public ConfigStatusRepository(configurationsContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
        public async Task<ConfigStatus> GetConfigByNameAsync(string configName)
        {
            try
            {
                return await Context.ConfigStatuses.Where(u => u.ConfigName == configName).FirstOrDefaultAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }
    }
}
