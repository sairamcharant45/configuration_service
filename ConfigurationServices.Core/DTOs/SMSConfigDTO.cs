using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class SMSConfigDTO
    {
        public string ApiUrl { get; set; }
        public string ApiKey { get; set; }
        public string ApiTokenUrl { get; set; }
        public string SenderId { get; set; }
        public string Text { get; set; }
        public string Channel { get; set; }
        public string TemplateId { get; set; }
        public string Route { get; set; }
        public string DCS { get; set; }
        public string FlashSms { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string AuthType { get; set; }
    }
}
