using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class Order
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        [JsonIgnore]
        public AppUser User { get; set; }
        public Payment Payment { get; set; }
        public DateTime RequestForConnectToBankUntilDate { get; set; }
        public DateTime ValidForAutoSoftDeleteIfNotPaidDate { get; set; }
        public OrderStatus Status { get; set; }
        [ConcurrencyCheck]
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public virtual ICollection<Appointment> Appointments { get; set; }
    }
    public enum OrderStatus
    {
        Active,
        Pending,
        Paid,
        NotPaidAutoDeleted,
        NoActiveAppointmentDeleted,
        ActiveButLock
    }
}
