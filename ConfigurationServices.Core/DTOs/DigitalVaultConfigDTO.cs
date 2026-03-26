using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class DigitalVaultConfigDTO
    {
        public string SupportedStandards { get; set; }
        public bool CloudWalletRequired { get; set; }
        public string CredentialVerification { get; set; }
        public string DataProviderUrl { get; set; }

        public List<string> SupportedStandardsList { get; set; }
        public List<string> CredentialVerificationList { get; set; }
    }
}
