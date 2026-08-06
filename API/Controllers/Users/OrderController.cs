using Application.Core;
using Application.Core.AppPagedList;
using Application.Interfaces.IAccessors;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Application.ControllersLogic.Users.Orders.DTOs;
using API.ActionFilters;

namespace API.Controllers.Users
{
    [ControllerName("Users: Order")]
    [Route("Users/[controller]")]
    [Authorize(Roles = Roles.User)]
    public class OrderController : BaseApiController
    {
        private readonly DataContext _context;
        private readonly IUserAccessor _userAccessor;

        public OrderController(DataContext context, IUserAccessor userAccessor)
        {
            _context = context;
            _userAccessor = userAccessor;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> List(ListDto dto)
        {
            var query = _context.Orders
                .Where(x => x.UserId == _userAccessor.GetUserId())
                .Include(x => x.Payment)
                .Include(x => x.Appointments)
                .ThenInclude(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .Include(x => x.Appointments)
                .ThenInclude(x => x.CustomPayments)
                .OrderByDescending(x => x.CreatedAt)
                .AsQueryable();

            if(dto.Status != null)
            {
                query = query.Where(x => x.Status == dto.Status);
            }

            var res = await query
                .CreatePagedListAsync(dto);
            
            return Ok(Result<PagedList<Order>>.Success(200, "عملیات با موفقیت انجام شد", res));
        }
        [HttpPost("[action]")]
        [AutoSoftDeleteExpiredActiveOrder]
        public async Task<IActionResult> GetActiveOrder()
        {
            var res = await _context.Orders
                .Include(x => x.Appointments.Where(y => y.Status == AppointmentStatus.Active))
                .ThenInclude(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .FirstOrDefaultAsync(x => x.UserId == _userAccessor.GetUserId() && x.Status == OrderStatus.Active);

            return Ok(Result<Order>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

    }
}
