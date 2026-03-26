using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class SubscriberGeneralConfigDTO
    {
        public int MobileNumberChangePolicy { get; set; }
        public int EmailIdChangePolicy { get; set; }
        public int IdDocumentUpdatePolicy { get; set; }
        public string AllowUsingMyTrust { get; set; }
    }
}
