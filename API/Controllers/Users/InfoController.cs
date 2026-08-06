using API.ActionFilters;
using Application.Core;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Application.ControllersLogic.Admins.WorkTimes.DTOs;
using MediatR;
using Application.Interfaces.IAccessors;

namespace API.Controllers.Users
{
    [ControllerName("Users: Info")]
    [Route("Users/[controller]")]
    [Authorize(Roles = Roles.User)]
    public class InfoController : BaseApiController
    {
        private readonly DataContext _context;
        private readonly IUserAccessor _userAccessor;

        public InfoController(DataContext context, IUserAccessor userAccessor)
        {
            _context = context;
            _userAccessor = userAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var t = new
            {
                TotalAppointments = await _context.Appointments.Where(x => x.Status == AppointmentStatus.Paid
                && x.UserId == _userAccessor.GetUserId()).CountAsync(),
                TotalReserved = await _context.Appointments.Where(x => x.Status == AppointmentStatus.Active
                && x.UserId == _userAccessor.GetUserId()).CountAsync(),
                TotalOrders = await _context.Orders.Where(x => x.Status == OrderStatus.Paid && x.UserId == _userAccessor.GetUserId()).CountAsync()
            };

            return Ok(Result<object>.Success(200, "عملیات با موفقیت انجام شد", t));
        }
    }
}
