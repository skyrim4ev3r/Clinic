using Application.Core.AppPagedList;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.Users.DTOs
{
    public class ListDto : PagedListInputWithFilterDto
    {
        public SingleRole? Role { get; set; }
    }
}
