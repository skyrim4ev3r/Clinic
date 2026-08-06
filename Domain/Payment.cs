using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Domain
{
    public class Payment
    {
        public string Id { get; set; }
        public string OrderId { get; set; }
        [JsonIgnore]
        public Order Order { get; set; }
        public long PayAmount { get; set; }
        public long FullAmount { get; set; }
        public string Authority { get; set; }
        public string RefId { get; set; }
        public string Error { get; set; }
        public bool? IsSuccess { get; set; }
    }
}
