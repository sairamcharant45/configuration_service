using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class UpdateBannerRequestDTO
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<BannerTextData> BannerTexts { get; set; } = new();

        public string UpdatedBy { get; set; } = string.Empty;
    }

}
