using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class MobileAppConfigDataDTO
    {
        public GeneralConfiguration GeneralConfig { get; set; }
        public List<UrlObject> AppUrls { get; set; }
        public List<ImageData> Banners { get; set; }
        public List<ImageData> SplashScreens { get; set; }
        public bool GeneralConfigUpdate { get; set; }
        public bool AppUrlConfigUpdate { get; set; }
        public bool BannersConfigUpdate { get; set; }
        public bool SplashScreensConfigUpdate { get; set; }
        public string LastUpdatedDate { get; set; }
    }
}
