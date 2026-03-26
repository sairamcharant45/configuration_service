using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class RabbitMQInstance
    {
        public string Name { get; set; }
        public string IP { get; set; }
        public string Port { get; set; }
    }

    public class RabbitMqService
    {
        public string ServiceName { get; set; }
        public string DatabaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class RabbitMqConfigDTO
    {
        public bool IsClusterEnabled { get; set; }
        public string ServerIP { get; set; }
        public string ServerPort { get; set; }
        public List<RabbitMQInstance> Instances { get; set; }
        public List<RabbitMqService> Services { get; set; }
    }
}
