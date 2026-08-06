using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class AdminAccessLevel
    {
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public bool CanManageAdmins { get; set; }
        public bool CanManageCustomers { get; set; }
        public bool CanManageAppointments { get; set; }
        public bool CanManageServices { get; set; }
        public bool CanAccessReports { get; set; }
        public bool CanManageAppointmentSettings { get; set; }
        public bool CanAccessAccounting { get; set; }
    }
}
