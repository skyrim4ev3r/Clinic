using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.ICaptchaServices.Models
{
    public class CaptchaResult
    {
        public string CaptchaCodeId { get; set; }
        public string CaptchaImage { get; set; }
    }
}
