using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class DigitalOnboardingConfigDTO
    {
        public string OnboardingOutsideCountry { get; set; }
        public string ModifyCapturedDetails { get; set; }
        public int UserDeviceHistory { get; set; }
        public string OnboardingAttempts { get; set; }
    }
}
