using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class ConfigStatusDTO
    {
        public bool GeneralConfigUpdate { get; set; }
        public bool AppUrlConfigUpdate { get; set; }
        public bool BannersConfigUpdate { get; set; }
        public bool SplashScreensConfigUpdate { get; set; }
    }
}
