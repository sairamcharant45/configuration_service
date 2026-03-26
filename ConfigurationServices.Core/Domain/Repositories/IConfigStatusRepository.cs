using ConfigurationServices.Core.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Repositories
{
    public interface IConfigStatusRepository : IGenericRepository<ConfigStatus>
    {
        public Task<ConfigStatus> GetConfigByNameAsync(string configName);
    }
}
