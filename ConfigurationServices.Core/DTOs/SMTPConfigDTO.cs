using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConfigurationServices.Core.DTOs
{
    public class SMTPConfigDTO
    {
        public string SMTPHost { get; set; }

        public int SMTPPort { get; set; }

        public string FromName { get; set; }

        public string MailSubject { get; set; }

        public string FromEmailAddress { get; set; }

        public string Template { get; set; }

        public string SMTPUserName { get; set; }

        public string SMTPPassword { get; set; }

        public bool RequireAuthentication { get; set; }

        public bool RequiresSSL { get; set; }

    }
}
