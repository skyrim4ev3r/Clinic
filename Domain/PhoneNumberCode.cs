using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class PhoneNumberCode
    {
        public string Id { get; set; }
        public string Code { get; set; }
        public int TryCounts { get; set; }
        public bool IsUsed { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime ExpiredAt { get; set; }

        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
