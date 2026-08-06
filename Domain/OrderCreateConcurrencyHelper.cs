using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class OrderCreateConcurrencyHelper
    {
        public string UserId { get; set; }
        public AppUser User { get; set; }
        [ConcurrencyCheck]
        public DateTime UpdatedAt { get; set; }
    }
}
