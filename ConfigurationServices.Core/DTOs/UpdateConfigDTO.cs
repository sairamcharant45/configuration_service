using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class UpdateConfigDTO
    {
        public string value { get; set; }
        public string updatedBy { get; set; }
        public string name { get; set; }
    }
}
