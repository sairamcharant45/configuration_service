using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class PriceModelConfigDTO
    {
        public string AllowPriceSlabs { get; set; }
        public string AllowOrganizationSpecificPriceSlabs { get; set; }
        public string AllowOfflinePayments { get; set; }
        public string DefaultSubscriberPaymentPlan { get; set; }
        public string DefaultOrganizationPaymentPlan { get; set; }
        public string AllowGlobalCurrenyForPayments { get; set; }
        public string AllowRefunds { get; set; }
        public List<string> SupportedPaymentMethods { get; set; }
        public string AllowTieredPricing { get; set; }
        public string DefaultPaymentGateway { get; set; }
        public string PaymentScreenVisibilityForZeroAmountPayments { get; set; }
    }
}
