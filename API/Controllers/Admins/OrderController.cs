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
using MediatR;
using System.Globalization;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: Order")]
    [Route("Admins/[controller]")]
    [AdminCanAccessAccounting]
    [Authorize(Roles = Roles.Admin)]
    public class OrderController : BaseApiController
    {
        private readonly DataContext _context;

        public OrderController(DataContext context)
        {
            _context = context;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> List(ListDto dto)
        {
            var query = _context.Orders
                .Include(x => x.Payment)
                .Include(x => x.Appointments)
                .ThenInclude(x => x.User)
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
                .Select(x => new
                {
                    x.User,
                    Oreder = x
                })
                .CreatePagedListAsync(dto);
            
            return Ok(Result<object>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

        [HttpPost("[action]/{userId}/{workTimeId}")]
        public async Task<IActionResult> CreateLockedOrder(string userId, string workTimeId)
        {
            var wt = await _context
                .WorkTimes
                .Include(x => x.Calendar)
                .FirstOrDefaultAsync(x => x.Id == workTimeId);
            if (wt == null)
                return BadRequest(Result<Unit>.Success(-400, "نوبت مورد نظر یافت نشد"));
            if (wt.Status != WorkTimeStatus.Free)
                return BadRequest(Result<Unit>.Success(-400, "نوبت مورد نظر رزرو شده است"));

            wt.Status = WorkTimeStatus.Reserved;

            var ps = new PersianCalendar();
            var date = ps.ToDateTime(wt.Year, wt.Month, wt.Day, 1, 1, 1, 1);

            var order = new Order
            {
                CreatedAt = DateTime.Now,
                Id = Guid.NewGuid().ToString(),
                RequestForConnectToBankUntilDate = date.AddDays(-6),
                Status = OrderStatus.ActiveButLock,
                UserId = userId,
                UpdatedAt = DateTime.Now,
                ValidForAutoSoftDeleteIfNotPaidDate = date.AddDays(-6).AddMinutes(60),
                
            };
            _context.Orders.Add(order);
            var ap = new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.Now,
                WorkTimeId = workTimeId,
                Status = AppointmentStatus.Active,
                UpdatedAt = DateTime.Now,
                UserId = userId,
                OrderId = order.Id,
            };
            _context.Appointments.Add(ap);

            await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, "عملیات با موفقیت انجام شد"));
        }

    }
}
