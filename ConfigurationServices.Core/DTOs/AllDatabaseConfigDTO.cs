using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class AllDatabaseConfigDTO
    {
        public MySqlConfigDTO MySql {  get; set; }
        public RedisConfigDTO Redis { get; set; }
        public RabbitMqConfigDTO RabbitMq { get; set; }
        public MongoDbConfigDTO MongoDb {  get; set; }
    }
}
