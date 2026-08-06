using Microsoft.AspNetCore.Identity;
using System.Text.Json.Serialization;

namespace Domain
{
    public class AppUser : IdentityUser
    {
        public string NationalNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public SingleRole Role { get; set; }
        public DateTime CreatedAt { get; set; }
        [JsonIgnore]
        public ICollection<Appointment> Appointments { get; set; }
        [JsonIgnore]
        public ICollection<Order> Orders { get; set; }
    }
    public enum SingleRole
    {
        User,
        Admin,
        SuperAdmin
    }
}
