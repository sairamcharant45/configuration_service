using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class MySqlInstance
    {
        public string Name { get; set; }
        public string IP { get; set; }
        public string Port { get; set; }
    }

    public class MySqlService
    {
        public string ServiceName { get; set; }
        public string DatabaseName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class MySqlConfigDTO
    {
        public bool IsProxyEnabled { get; set; }
        public string ServerIP { get; set; }
        public string ServerPort { get; set; }
        public List<MySqlInstance> Instances { get; set; }
        public List<MySqlService> Services { get; set; }
    }

}
