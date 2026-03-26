using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class PaymentConfigDTO
    {
        public string Category { get; set; }
        public string Currency { get; set; }
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string PaymentUrl { get; set; }
        public string TokenUrl { get; set; }
        public string WalletId { get; set; }
        public string ExternalId { get; set; }
    }
}
