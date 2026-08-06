using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ICaptchaServices.Models
{
    public class CaptchaCode
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public DateTime ExpireAt { get; set; }
        public bool IsAuto { get; set; }
    }
}