using ConfigurationServices.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IDatabaseConfigRepository: IGenericRepository<DatabaseConfig>
    {
        public Task<IEnumerable<DatabaseConfig>> GetDatabaseConfigListAsync();
        public Task<DatabaseConfig> GetDatabaseConfigByNameAsync(string dbname);
        public Task<bool> UpdateDatabaseConfigByNameAsync(DatabaseConfig config);
    }
}
