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
    public class DatabaseConfigRepository: GenericRepository<DatabaseConfig, configurationsContext>,
        IDatabaseConfigRepository
    {
        private readonly ILogger _logger;
        public DatabaseConfigRepository(configurationsContext context, ILogger logger) : base(context, logger)
        {
            _logger = logger;
        }
        public async Task<IEnumerable<DatabaseConfig>> GetDatabaseConfigListAsync()
        {
            try
            {
                return await Context.DatabaseConfigs.ToListAsync();
            }
            catch (Exception error)
            {
                return null;
            }
        }
        public async Task<DatabaseConfig> GetDatabaseConfigByNameAsync(string dbname)
        {
            try
            {
                return await Context.DatabaseConfigs.FirstOrDefaultAsync(db => db.DatabaseName == dbname);
            }
            catch (Exception error)
            {
                return null;
            }
        }
        public async Task<bool> UpdateDatabaseConfigByNameAsync(DatabaseConfig config)
        {
            try
            {
                var dbData = await Context.DatabaseConfigs.FirstOrDefaultAsync(c => c.DatabaseName == config.DatabaseName);

                if (dbData != null)
                {
                    dbData.DatabaseCredentials = config.DatabaseCredentials;
                    dbData.UpdatedBy = config.UpdatedBy;
                    dbData.UpdatedTime = DateTime.Now;
                    await Context.SaveChangesAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception error)
            {
                return false;
            }
        }
    }
}
