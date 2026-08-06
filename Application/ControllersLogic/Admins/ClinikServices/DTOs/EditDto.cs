using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.ClinikServices.DTOs
{
    public class EditDto
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public bool IsHidden { get; set; }
        public long AmountToPay { get; set; }
        public long FullAmount { get; set; }
        public int TotalMinutes { get; set; }
    }
}
