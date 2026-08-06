using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class ClinikService
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public int Index { get; set; }
        public bool IsHidden { get; set; }
        public long AmountToPay { get; set; }
        public long FullAmount { get; set; }
        public int TotalMinutes { get; set; }
        [JsonIgnore]
        public ICollection<WorkTime> WorkTimes { get; set; }
    }
}
