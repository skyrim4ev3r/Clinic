using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class WorkTime
    {
        public string Id { get; set; }
        public WorkTimeStatus Status { get; set; }
        [ConcurrencyCheck]
        public DateTime UpdatedAt { get; set; }
        //[NonSerialized]
        //public bool IsReserved { get; set; }
        public int StarteTimeMinute { get; set; }
        public int FinishTimeMinute { get; set; }
        public string ClinikServiceId { get; set; }
        public ClinikService ClinikService { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int Day { get; set; }
        public Calendar Calendar { get; set; }
        [JsonIgnore]
        public ICollection<Appointment> Appointments { get; set; }
    }
    public enum WorkTimeStatus
    {
        Free,
        Reserved,
        Pending,
        Paid
    }
}
