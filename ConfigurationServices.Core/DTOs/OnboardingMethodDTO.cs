using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class OnboardingMethodDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string LOA { get; set; }

        public string methodId { get; set; }

        public bool? NfcSupported { get; set; }
        public string CaptureIdImage { get; set; }
        public string ApplicableStakeHolder { get; set; }
        public List<string> DataCapturingMethods { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
