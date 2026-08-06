using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class Calendar
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public bool IsAvaiable { get; set; }

        [JsonIgnore]
        public ICollection<WorkTime> WorkTimes { get; set; }
    }
}
