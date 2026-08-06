using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class AppRefreshToken
    {
        public string Id { get; set; }
        public DateTime ExpireAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsInvoked { get; set; }
        public string RefreshToken { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
    }
}
