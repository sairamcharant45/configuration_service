using ConfigurationServices.Core.Domain.Services;
using ConfigurationServices.Core.Domain.Services.Communication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace ConfigurationServices.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseConfigurationController : ControllerBase
    {
        private readonly IDatabaseConfigService _databaseConfigService;

        public DatabaseConfigurationController(IDatabaseConfigService databaseConfigService)
        {
            _databaseConfigService = databaseConfigService;
        }

        // Get All Database Config
        [HttpGet]
        [Route("GetAllDatabasesConfig")]
        public async Task<IActionResult> GetAllDatabasesConfig()
        {
            var res = await _databaseConfigService.GetAllDatabasesConfig();
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }

        // MySQL Database Config
        [HttpGet]
        [Route("GetMySqlDatabaseConfig")]
        public async Task<IActionResult> GetMySqlDatabaseConfig()
        {
            var res = await _databaseConfigService.GetMySQLDatabaseConfig();
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }

        // Redis Database Config
        [HttpGet]
        [Route("GetRedisDatabaseConfig")]
        public async Task<IActionResult> GetRedisDatabaseConfig()
        {
            var res = await _databaseConfigService.GetRedisDatabaseConfig();
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }

        // RabbitMq Database Config
        [HttpGet]
        [Route("GetRabbitMqDatabaseConfig")]
        public async Task<IActionResult> GetRabbitMqDatabaseConfig()
        {
            var res = await _databaseConfigService.GetRabbitMqDatabaseConfig();
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }

        // MongoDB Database Config
        [HttpGet]
        [Route("GetMongoDbDatabaseConfig")]
        public async Task<IActionResult> GetMongoDbDatabaseConfig()
        {
            var res = await _databaseConfigService.GetMongoDbDatabaseConfig();
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }

        [HttpGet]
        [Route("GetDataBaseConfigByServiceName")]
        public async Task<IActionResult> GetDataBaseConfigByServiceName(string serviceName)
        {
            var res = await _databaseConfigService.GetDbDetailsByServiceName(serviceName);
            APIResponse result = new APIResponse();
            result.Success = res.Success;
            result.Result = res.Resource;
            result.Message = res.Message;
            return Ok(result);
        }
    }
}
