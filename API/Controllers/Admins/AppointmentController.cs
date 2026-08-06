using Application.Core;
using Application.Core.AppPagedList;
using Application.Interfaces.IAccessors;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Application.ControllersLogic.Admins.Appointments.DTOs;
using API.ActionFilters;
using MediatR;
using System.Globalization;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: Appointment")]
    [Route("Admins/[controller]")]
    [AdminCanAccessAccounting]
    [Authorize(Roles = Roles.Admin)]
    public class AppointmentController : BaseApiController
    {
        private readonly DataContext _context;

        public AppointmentController(DataContext context)
        {
            _context = context;
        }

        [HttpPost("[action]/{year}/{month}/{day}")]
        public async Task<IActionResult> List(int year, int month, int day)
        {
            var query = _context.Appointments
                .Include(x => x.User)
                .Include(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .Include(x => x.CustomPayments)
                .OrderByDescending(x => x.CreatedAt)
                .Where(x => x.WorkTime.Month == month && x.WorkTime.Year == year && x.WorkTime.Day == day)
                .AsQueryable();

            var res = await query
                .ToListAsync();
            
            return Ok(Result<List<Appointment>>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var res = await _context.Orders
                .Include(x => x.Appointments.Where(y => y.Status == AppointmentStatus.Active))
                .ThenInclude(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .FirstOrDefaultAsync(x => x.Appointments.Any(y => y.Id == id));

            if (res == null)
                return BadRequest(Result<Unit>.Success(-400, "شناسه معتبر نیست"));

            if (res.Status == OrderStatus.Pending || res.Status == OrderStatus.Paid)
                return BadRequest(Result<Unit>.Success(-400, "نوبت های ارجاع داده شده به بانک قابلیت حذف دستی ندارند"));

            if (res.Status == OrderStatus.NotPaidAutoDeleted || res.Status == OrderStatus.NoActiveAppointmentDeleted)
                return BadRequest(Result<Unit>.Success(-400, "نوبت قبلا حذف شده است"));

            if (res.Status == OrderStatus.NotPaidAutoDeleted || res.Status == OrderStatus.NoActiveAppointmentDeleted)
                return BadRequest(Result<Unit>.Success(-400, "نوبت قبلا حذف شده است"));

            if (res.Status == OrderStatus.Active || res.Status == OrderStatus.ActiveButLock)
            {
                var x = res.Appointments.FirstOrDefault(y => y.Id == id);
                x.Status = AppointmentStatus.DeletedByAdmin;
                x.WorkTime.Status = WorkTimeStatus.Free;
                x.WorkTime.UpdatedAt = DateTime.Now;
                x.UpdatedAt = DateTime.Now;

                if(!res.Appointments.Any(y => y.Status == AppointmentStatus.Active))
                {
                    res.Status = OrderStatus.NoActiveAppointmentDeleted;
                    res.UpdatedAt = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return Ok(Result<Unit>.Success(200, "نوبت حذف شد"));
            }

            return BadRequest(Result<Unit>.Success(200, "حالت پیش بینی نشده رخ داده است"));
        }
    }    
}
