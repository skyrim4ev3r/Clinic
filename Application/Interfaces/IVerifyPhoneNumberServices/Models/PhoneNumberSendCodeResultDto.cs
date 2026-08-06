using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IVerifyPhoneNumberServices.Models
{
    public class PhoneNumberSendCodeResultDto
    {
        public string PhoneNumberCodeId { get; set; }
        public int TotalSeconds { get; set; }
    }
}
