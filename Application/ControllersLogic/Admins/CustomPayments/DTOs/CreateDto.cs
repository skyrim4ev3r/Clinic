using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.CustomPayments.DTOs
{
    public class CreateDto
    {
        public long Amount { get; set; }
        public string Description { get; set; }
    }
}
