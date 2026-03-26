using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class RedisCluster
    {
        public string ClusterName { get; set; }
        public string IP { get; set; }
        public string Port { get; set; }
        public string Password { get; set; }
    }

    public class RedisConfigDTO
    {
        public bool IsClusterEnabled { get; set; }
        public bool AllowAdmin { get; set; }
        public bool AbortConnect { get; set; }
        public List<RedisCluster> Clusters { get; set; }
    }
}
