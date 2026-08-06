using Application.Core.AppPagedList;
using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Users.Orders.DTOs
{
    public class ListDto : PagedListInputDto
    {
        public OrderStatus? Status { get; set; }
    }
}
