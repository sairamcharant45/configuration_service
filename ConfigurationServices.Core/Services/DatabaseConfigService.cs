using ConfigurationServices.Core.Domain.Models;
using ConfigurationServices.Core.Domain.Repositories;
using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using ConfigurationServices.Core.DTOs;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.Services
{
    public class DatabaseConfigService : IDatabaseConfigService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DatabaseConfigService> _logger;
        public DatabaseConfigService(IUnitOfWork unitOfWork, ILogger<DatabaseConfigService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ServiceResult> GetDatabaseConfigListAsync()
        {
            var dblist = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigListAsync();
            if (dblist != null)
            {
                return new ServiceResult(true, "Get DatabaseConfig List successfull", dblist);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
        }

        public async Task<ServiceResult> UpdateDatabaseConfigListAsync(string data)
        {
            var obj = JsonConvert.DeserializeObject<IEnumerable<DatabaseConfig>>(data);

            foreach (var db in obj)
            {
                var res = await _unitOfWork.DatabaseConfiguration.UpdateDatabaseConfigByNameAsync(db);
                if (res == false)
                {
                    return new ServiceResult(false, "Failed to get DatabaseConfig List");
                }
            }
            return new ServiceResult(true, "Updated DatabaseConfig List successfully");
        }

        public async Task<ServiceResult> GetDatabaseConfigByNameAsync(string dbname)
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync(dbname);
            if (db != null)
            {
                return new ServiceResult(true, "Get DatabaseConfigByName successfull", db);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DatabaseConfigByName");
            }
        }

        public async Task<ServiceResult> UpdateDatabaseConfigByNameAsync(UpdateConfigDTO updateConfigDTO)
        {
            try
            {
                var config = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync(updateConfigDTO.name);
                if (config == null)
                {
                    return new ServiceResult(false, "Failed to get Database Config by Name", null);
                }
                config.DatabaseCredentials = updateConfigDTO.value;
                config.UpdatedBy = updateConfigDTO.updatedBy;
                config.UpdatedTime = DateTime.Now;
                _unitOfWork.DatabaseConfiguration.Update(config);
                await _unitOfWork.SaveAsync();
                return new ServiceResult(true, "Updated Database Config Successfully", config);
            }
            catch (Exception ex)
            {
                return new ServiceResult(false, ex.Message);
            }
        }

        public async Task<ServiceResult> GetAllDatabasesConfigList()
        {
            var dblist = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigListAsync();
            if (dblist != null)
            {
                return new ServiceResult(true, "Get DatabaseConfig List successfull", dblist);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
        }

        public async Task<ServiceResult> GetAllDatabasesConfig()
        {
            var mysql = await GetMySQLDatabaseConfig();
            if (mysql == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
            var mysqldata = (MySqlConfigDTO)mysql.Resource;

            var redis = await GetRedisDatabaseConfig();
            if (redis == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
            var redisdata = (RedisConfigDTO)redis.Resource;

            var rabbitMq = await GetRabbitMqDatabaseConfig();
            if (rabbitMq == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
            var rabbitMqdata = (RabbitMqConfigDTO)rabbitMq.Resource;

            var mongoDb = await GetMongoDbDatabaseConfig();
            if (mongoDb == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
            var mongoDbdata = (MongoDbConfigDTO)mongoDb.Resource;

            var dblist = new AllDatabaseConfigDTO()
            {
                MySql = mysqldata,
                Redis = redisdata,
                RabbitMq = rabbitMqdata,
                MongoDb = mongoDbdata
            };
            
            
            if (dblist != null)
            {
                return new ServiceResult(true, "Get DatabaseConfig List successfull", dblist);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DatabaseConfig List");
            }
        }
        public async Task<ServiceResult> GetMySQLDatabaseConfig()
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("MySQL");
            if (db != null)
            {
                var data = db.DatabaseCredentials;
                MySqlConfigDTO result = new MySqlConfigDTO();
                if (data != null)
                {
                    result = JsonConvert.DeserializeObject<MySqlConfigDTO>(data);
                }
                return new ServiceResult(true, "Get MySql Database config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get MySql Database Config");
            }
        }
        public async Task<ServiceResult> GetMySQLDatabaseConfigByServiceName(string Name)
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("MySQL");
            if (db != null)
            {
                var data = db.DatabaseCredentials;

                MySqlConfigDTO result = new MySqlConfigDTO();

                if (data == null)
                {
                    return new ServiceResult(false, "Failed to get MySql Database Config");
                }

                var mysqlConfig=JsonConvert.DeserializeObject<MySqlConfigDTO>(data);

                result.ServerIP = mysqlConfig.ServerIP;

                result.ServerPort = mysqlConfig.ServerPort;

                result.Instances = mysqlConfig.Instances;

                List<MySqlService> list = new List<MySqlService>();

                foreach(var service in mysqlConfig.Services)
                {
                    if (service.ServiceName == Name)
                    { 
                        list.Add(service);
                    }
                }

                result.Services = list;
                return new ServiceResult(true, "Get MySql Database config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get MySql Database Config");
            }
        }

        public async Task<ServiceResult> GetRedisDatabaseConfig()
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("Redis");
            if (db != null)
            {
                var data = db.DatabaseCredentials;
                RedisConfigDTO result = new RedisConfigDTO();
                if (data != null)
                {
                    result = JsonConvert.DeserializeObject<RedisConfigDTO>(data);
                }
                return new ServiceResult(true, "Get Redis Database Config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get Redis Database Config");
            }
        }

        public async Task<ServiceResult> GetRabbitMqDatabaseConfig()
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("RabbitMQ");
            if (db != null)
            {
                var data = db.DatabaseCredentials;
                RabbitMqConfigDTO result = new RabbitMqConfigDTO();
                if (data != null)
                {
                    result = JsonConvert.DeserializeObject<RabbitMqConfigDTO>(data);
                }
                return new ServiceResult(true, "Get RabbitMQ Database Config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get RabbitMQ Database Config");
            }
        }

        public async Task<ServiceResult> GetRabbitMqDatabaseConfigByServiceName(string Name)
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("RabbitMQ");
            if (db != null)
            {
                var data = db.DatabaseCredentials;
                RabbitMqConfigDTO result = new RabbitMqConfigDTO();

                if (data == null)
                {
                    return new ServiceResult(false, "Failed to get RabbitMQ Database Config");
                    
                }

                var rabbitMqConfig = JsonConvert.DeserializeObject<RabbitMqConfigDTO>(data);

                result.ServerIP = rabbitMqConfig.ServerIP;

                result.ServerPort = rabbitMqConfig.ServerPort;

                result.Instances = rabbitMqConfig.Instances;

                List<RabbitMqService> list = new List<RabbitMqService>();

                foreach (var service in rabbitMqConfig.Services)
                {
                    if (service.ServiceName == Name)
                    {
                        list.Add(service);
                    }
                }

                result.Services = list;
                

                return new ServiceResult(true, "Get RabbitMQ Database Config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get RabbitMQ Database Config");
            }
        }

        public async Task<ServiceResult> GetMongoDbDatabaseConfig()
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("MongoDB");
            if (db != null)
            {
                var data = db.DatabaseCredentials;
                MongoDbConfigDTO result = new MongoDbConfigDTO();
                if (data != null)
                {
                    result = JsonConvert.DeserializeObject<MongoDbConfigDTO>(data);
                }
                return new ServiceResult(true, "Get MongoDB Database Config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get MongoDB Database Config");
            }
        }

        public async Task<ServiceResult> GetMongoDbDatabaseConfigByServiceName(string Name)
        {
            var db = await _unitOfWork.DatabaseConfiguration.GetDatabaseConfigByNameAsync("MongoDB");
            if (db != null)
            {
                var data = db.DatabaseCredentials;

                MongoDbConfigDTO result = new MongoDbConfigDTO();

                if (data == null)
                {
                    return new ServiceResult(false, "Failed to get MongoDB Database Config");
                }

                var MongoServiceConfig= JsonConvert.DeserializeObject<MongoDbConfigDTO>(data);

                result.AuthSource = MongoServiceConfig.AuthSource;

                result.ReadPreference = MongoServiceConfig.ReadPreference;

                result.AppName = MongoServiceConfig.AppName;

                result.Ssl = MongoServiceConfig.Ssl;

                result.Instances = MongoServiceConfig.Instances;

                List<MongoDbService> list = new List<MongoDbService>();

                foreach (var service in MongoServiceConfig.Services)
                {
                    if (service.ServiceName == Name)
                    {
                        list.Add(service);
                    }
                }

                result.Services = list;
                return new ServiceResult(true, "Get MongoDB Database Config successfull", result);
            }
            else
            {
                return new ServiceResult(false, "Failed to get MongoDB Database Config");
            }
        }

        public async Task<ServiceResult> GetDbDetailsByServiceName(string Name)
        {
            var mysql = await GetMySQLDatabaseConfigByServiceName(Name);
            if (mysql == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfigByServiceName List");
            }
            var mysqldata = (MySqlConfigDTO)mysql.Resource;

            var redis = await GetRedisDatabaseConfig();
            if (redis == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfigByServiceName List");
            }
            var redisdata = (RedisConfigDTO)redis.Resource;

            var rabbitMq = await GetRabbitMqDatabaseConfigByServiceName(Name);
            if (rabbitMq == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfigByServiceName List");
            }
            var rabbitMqdata = (RabbitMqConfigDTO)rabbitMq.Resource;

            var mongoDb = await GetMongoDbDatabaseConfigByServiceName(Name);
            if (mongoDb == null)
            {
                return new ServiceResult(false, "Failed to get DatabaseConfigByServiceName List");
            }
            var mongoDbdata = (MongoDbConfigDTO)mongoDb.Resource;

            var dblist = new AllDatabaseConfigDTO()
            {
                MySql = mysqldata,
                Redis = redisdata,
                RabbitMq = rabbitMqdata,
                MongoDb = mongoDbdata
            };


            if (dblist != null)
            {
                return new ServiceResult(true, "Get DatabaseConfigByServiceName successfull", dblist);
            }
            else
            {
                return new ServiceResult(false, "Failed to get DatabaseConfigByServicename");
            }
        }
    }
}
