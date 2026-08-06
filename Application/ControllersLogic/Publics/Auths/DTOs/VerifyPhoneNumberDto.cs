using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Publics.Auths.DTOs
{
    public class VerifyPhoneNumberDto
    {
        public string PhoneNumberCodeId { get; set; }
        public string Code { get; set; }
    }
}
