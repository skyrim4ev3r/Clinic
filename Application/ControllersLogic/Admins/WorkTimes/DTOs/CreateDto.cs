using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.WorkTimes.DTOs
{
    public class CreateDto
    {
        public int StartMinute { get; set; }
        public int FinishMinute { get; set; }
        public string ClinikServiceId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
    }
}
