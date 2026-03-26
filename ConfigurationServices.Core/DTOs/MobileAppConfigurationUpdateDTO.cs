using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class MobileAppConfigurationUpdateDTO
    {
        public GeneralConfiguration GeneralConfig { get; set; }
        public List<UrlObject> AppUrls { get; set; }
        public List<ImageData> Banners { get; set; }
        public List<ImageData> SplashScreens { get; set; }
    }
    public class GeneralConfiguration
    {
        public string AppName { get; set; }
        public string Currency { get; set; }
        public List<string> SupportedDocs { get; set; }
        public bool OtpByPassDefault { get; set; }
        public bool FaceByPassDefault { get; set; }
        public string MainMenuLogo { get; set; }
        public string AppLogo { get; set; }
        public string PoweredBycompanylogo { get; set; }
    }

    public class UrlObject
    {
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class ImageData
    {
        public string Name { get; set; }
        public string Data { get; set; }
    }

    public enum BannerPosition
    {
        LEFT,
        CENTRED,
        RIGHT
    }

    public class BannerTextData
    {
        public string Name { get; set; } = string.Empty;
        public string BannerEn { get; set; } = string.Empty;
        public string BannerAr { get; set; } = string.Empty;
        public string? BannerIcon { get; set; } 
        public string BannerPosition { get; set; } = "CENTRED";

    }


}
