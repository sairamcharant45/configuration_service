using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Domain.Services
{
    public interface IDatabaseConfigService
    {
        public Task<ServiceResult> GetDatabaseConfigListAsync();
        public Task<ServiceResult> UpdateDatabaseConfigListAsync(string data);
        public Task<ServiceResult> GetDatabaseConfigByNameAsync(string dbname);
        public Task<ServiceResult> UpdateDatabaseConfigByNameAsync(UpdateConfigDTO updateConfigDTO);
        public Task<ServiceResult> GetAllDatabasesConfig();
        public Task<ServiceResult> GetMySQLDatabaseConfig();
        public Task<ServiceResult> GetRedisDatabaseConfig();
        public Task<ServiceResult> GetRabbitMqDatabaseConfig();
        public Task<ServiceResult> GetMongoDbDatabaseConfig();
        public Task<ServiceResult> GetDbDetailsByServiceName(string Name);
    }
}
