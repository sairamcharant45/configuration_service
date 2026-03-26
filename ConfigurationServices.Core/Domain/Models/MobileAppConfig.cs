using System;
using System.Collections.Generic;

namespace ConfigurationServices.Core.Domain.Models
{
    public partial class MobileAppConfig
    {
        public int Id { get; set; }
        public string ConfigName { get; set; } = null!;
        public string? ConfigValue { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
