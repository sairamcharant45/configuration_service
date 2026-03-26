using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class GetLatestBannerTextsResponseDTO
    {
        public string LatestBannerTextId { get; set; } = string.Empty;
        public List<BannerTextData>? BannerTexts { get; set; }
    }

}
