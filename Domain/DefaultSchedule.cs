using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class DefaultSchedule
    {
        public string Id { get; set; }
        public int StartMinute { get; set; }
        public int FinishMinute { get; set; }
        public string ClinikServiceId { get; set; }
        public ClinikService ClinikService { get; set; }
    }
}
