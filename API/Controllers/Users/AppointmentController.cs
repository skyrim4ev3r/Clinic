using API.ActionFilters;
using Application.ControllersLogic.Users.Appointments.DTOs;
using Application.Core;
using Application.Core.AppPagedList;
using Application.Interfaces.IAccessors;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Globalization;

namespace API.Controllers.Users
{
    [ControllerName("Users: Appointment")]
    [Route("Users/[controller]")]
    [Authorize(Roles = Roles.User)]
    public class AppointmentController : BaseApiController
    {
        private readonly DataContext _context;
        private readonly IUserAccessor _userAccessor;

        public AppointmentController(DataContext context, IUserAccessor userAccessor)
        {
            _context = context;
            _userAccessor = userAccessor;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> List(PagedListInputDto dto)
        {            
            var res = await _context.Appointments
                .Include(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .Include(x => x.CustomPayments)
                .Where(x => x.UserId == _userAccessor.GetUserId())
                .OrderByDescending(x => x.CreatedAt)
                .CreatePagedListAsync(dto);
            return Ok(Result<PagedList<Appointment>>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

        [HttpPost("[action]/{year}/{month}/{day}")]
        public async Task<IActionResult> List(int year, int month, int day)
        {
            var query = _context.Appointments
                .Include(x => x.User)
                .Include(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .Include(x => x.CustomPayments)
                .OrderByDescending(x => x.WorkTime.Year)
                .ThenBy(x => x.WorkTime.Month)
                .ThenBy(x => x.WorkTime.Day)
                .ThenBy(x => x.WorkTime.StarteTimeMinute)
                .Where(x => x.WorkTime.Month == month && x.WorkTime.Year == year && x.WorkTime.Day == day
                && x.UserId == _userAccessor.GetUserId())
                .AsQueryable();

            var res = await query
                .ToListAsync();

            return Ok(Result<List<Appointment>>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> GetActivePiad()
        {
            PersianCalendar ps = new PersianCalendar();
            var day = ps.GetDayOfMonth(DateTime.Now.Date);
            var month = ps.GetMonth(DateTime.Now.Date);
            var year = ps.GetYear(DateTime.Now.Date);
            var query = _context.Appointments
                .Include(x => x.User)
                .Include(x => x.WorkTime)
                .ThenInclude(x => x.ClinikService)
                .Include(x => x.CustomPayments)
                .OrderByDescending(x => x.WorkTime.Year)
                .ThenBy(x => x.WorkTime.Month)
                .ThenBy(x => x.WorkTime.Day)
                .ThenBy(x => x.WorkTime.StarteTimeMinute)
                .Where(x => x.WorkTime.Month >= month && x.WorkTime.Year >= year && x.WorkTime.Day >= day && x.Status == AppointmentStatus.Paid
                && x.UserId == _userAccessor.GetUserId())
                .AsQueryable();

            var res = await query
                .ToListAsync();

            return Ok(Result<List<Appointment>>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

        [HttpPost]
        [AutoSoftDeleteExpiredActiveOrder]
        public async Task<IActionResult> Create(CreateDto dto)
        {
            var wt = await _context
                .WorkTimes
                .Include(x => x.Calendar)
                .FirstOrDefaultAsync(x => x.Id == dto.WorkTimeId);
            if(wt == null)
                return BadRequest(Result<Unit>.Success(-400, "نوبت مورد نظر یافت نشد"));
            if (wt.Calendar.IsAvaiable == false)
                return BadRequest(Result<Unit>.Success(-400, "در روز مورد نظر خدماتی ارائه نمیگردد"));
            if(wt.Status != WorkTimeStatus.Free)
                return BadRequest(Result<Unit>.Success(-400, "نوبت مورد نظر رزرو شده است"));

            wt.Status = WorkTimeStatus.Reserved;
            var activeOrder = await _context.Orders
                .FirstOrDefaultAsync(x => x.Status == OrderStatus.Active &&
                x.UserId == _userAccessor.GetUserId());
            if(activeOrder == null)
            {
                activeOrder = new Order
                {
                    Status = OrderStatus.Active,
                    CreatedAt = DateTime.Now,
                    Id = Guid.NewGuid().ToString(),
                    UpdatedAt = DateTime.Now,
                    UserId = _userAccessor.GetUserId(),
                    RequestForConnectToBankUntilDate = DateTime.Now.AddMinutes(40),
                    ValidForAutoSoftDeleteIfNotPaidDate = DateTime.Now.AddMinutes(70)
                };
                _context.Orders.Add(activeOrder);

                var orderCreateConcurrencyHelper = await _context.OrderCreateConcurrencyHelpers
                    .FirstOrDefaultAsync(x => x.UserId == _userAccessor.GetUserId());
                if(orderCreateConcurrencyHelper == null)
                {
                    _context.OrderCreateConcurrencyHelpers.Add(new OrderCreateConcurrencyHelper
                    {
                        UpdatedAt = DateTime.Now,
                        UserId = _userAccessor.GetUserId()
                    });
                }
                else
                {
                    orderCreateConcurrencyHelper.UpdatedAt = DateTime.Now;
                }
            }

            var ap = new Appointment
            {
                Id = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.Now,
                WorkTimeId = dto.WorkTimeId,
                Status = AppointmentStatus.Active,
                UpdatedAt = DateTime.Now,
                UserId = _userAccessor.GetUserId(),
                OrderId = activeOrder.Id
            };
            _context.Appointments.Add(ap);

            await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, "عملیات با موفقیت انجام شد"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var order = await _context
                .Orders
                .Where(x => x.Appointments.Any(y => y.Id == id) && x.UserId == _userAccessor.GetUserId())
                .Include(x => x.Appointments)
                .ThenInclude(x => x.WorkTime)
                .FirstOrDefaultAsync();
            if (order == null)
                return BadRequest(Result<Unit>.Success(-400, "نوبت مورد نظر یافت نشد"));

            var x = order.Appointments.First(x => x.Id == id);
            if(x.Status != AppointmentStatus.Active)
            {
                return BadRequest(Result<Unit>.Success(-400, "نوبت مورد نظر قابلیت حذف ندارد"));
            }
            x.Status = AppointmentStatus.DeletedByUser;
            x.UpdatedAt = DateTime.Now;
            x.WorkTime.UpdatedAt = DateTime.Now;
            x.WorkTime.Status = WorkTimeStatus.Free;
            order.UpdatedAt = DateTime.Now;
            if(! order.Appointments.Any(x => x.Status == AppointmentStatus.Active
            || x.Status == AppointmentStatus.Paid
            || x.Status == AppointmentStatus.Pending))
            {
                order.Status = OrderStatus.NoActiveAppointmentDeleted;
            }
            await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, "عملیات با موفقیت انجام شد"));
        }
    }
}
