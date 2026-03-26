using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class OrganizationConfigDTO
    {
        public string IsEsealMandatoryForAllOrganizations { get; set; }
        public string AllowOrganizationOnboardingWithoutROCcheck { get; set; }
        public string IsEmailOTPRequiredForDifferentMails { get; set; }
        public string IsEmailOTPRequiredForSameMails { get; set; }
        public string IsConsentRequiredForOrganizationuser { get; set; }
    }
}
