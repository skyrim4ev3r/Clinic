using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.DefaultSchedules.DTOs
{
    public class ListDto
    {
        public string Id { get; set; }
        public int StartMinute { get; set; }
        public int FinishMinute { get; set; }
        public string ClinikServiceId { get; set; }
        public string Title { get; set; }
        public int Index { get; set; }
        public bool IsHidden { get; set; }
        public long AmountToPay { get; set; }
        public long FullAmount { get; set; }
        public int TotalMinutes { get; set; }
    }
}
