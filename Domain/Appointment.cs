using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class Appointment
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public AppUser User { get; set; }
        public long AmountToPay { get; set; }
        public long FullAmount { get; set; }
        public AppointmentStatus Status { get; set; }
        [ConcurrencyCheck]
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string WorkTimeId { get; set; }
        public WorkTime WorkTime { get; set; }
        public string OrderId { get; set; }
        [JsonIgnore]
        public Order Order { get; set; }
        public ICollection<CustomPayment> CustomPayments { get; set; }
    }
    public enum AppointmentStatus
    {
        Active,
        Pending,
        Paid,
        NotPaidDeletedAuto,
        DeletedByUser,
        DeletedByAdmin,
    }
}
