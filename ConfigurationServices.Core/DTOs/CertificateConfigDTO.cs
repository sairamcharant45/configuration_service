using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class CertificateConfigDTO
    {
        public string SubscriberCertificates { get; set; }

        public string PinRequiredForCertificates { get; set; }

        public string AllowSamePinInCaseOfDualCertificates { get; set; }

        public int CertificateValidity { get; set; }

        public int EsealCertificateValidity { get; set; }

        public int SystemCertificateValidity { get; set; }

        public int VCIssuerCertificateValidity { get; set; }

        public int ChangeCertificatePinPolicy { get; set; }

        public int PinHistory { get; set; }

        public List<string> PinComplexityRequirementList { get; set; }
    }
}
