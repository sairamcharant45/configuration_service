using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class AddBannerRequestDTO
    {
        public string Name { get; set; } = null!;
        public List<BannerTextData> Banners { get; set; } = new();
        public string CreatedBy { get; set; } = null!;
    }

}
