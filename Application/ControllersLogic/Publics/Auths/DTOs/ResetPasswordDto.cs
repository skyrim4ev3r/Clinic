using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Publics.Auths.DTOs
{
    public class ResetPasswordDto
    {
        public string ResetToken { get; set; }
        public string UserName { get; set; }
        public string NewPassword { get; set; }
    }
}
