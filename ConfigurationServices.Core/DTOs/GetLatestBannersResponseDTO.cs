using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class GetLatestBannersResponseDTO
    {
        public string LatestBannerId { get; set; } = string.Empty;
        public List<ImageData> Banners { get; set; }
    }


}
