using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class CustomPayment
    {
        public string Id { get; set; }
        public string AppointmentId { get; set; }
        [JsonIgnore]
        public Appointment Appointment { get; set; }
        public long Amount { get; set; }
        public bool IsDeleted { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
