using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class MongoDbInstance
    {
        public string Name { get; set; }
        public string IP { get; set; }
        public string Port { get; set; }
    }

    public class MongoDbService
    {
        public string ServiceName { get; set; }
        public string DatabaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class MongoDbConfigDTO
    {
        public bool IsClusterEnabled { get; set; }
        public string AuthSource { get; set; }
        public string ReadPreference { get; set; }
        public string AppName { get; set; }
        public bool Ssl { get; set; }
        public List<MongoDbInstance> Instances { get; set; }
        public List<MongoDbService> Services { get; set; }
    }
}
