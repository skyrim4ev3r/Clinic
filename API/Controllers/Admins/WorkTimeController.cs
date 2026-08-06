using API.ActionFilters;
using Application.Core;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using Application.ControllersLogic.Admins.WorkTimes.DTOs;
using MediatR;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: WorkTime")]
    [Route("Admins/[controller]")]
    //[AdminCanAccessAccounting]
    [Authorize(Roles = Roles.Admin)]
    public class WorkTimeController : BaseApiController
    {
        private readonly DataContext _context;

        public WorkTimeController(DataContext context)
        {
            _context = context;
        }

        [HttpPost("[action]/{y}/{m}/{d}")]
        public async Task<IActionResult> List(int y, int m, int d)
        {
            var res = await _context.WorkTimes
                .Include(x => x.Appointments)
                .ThenInclude(x => x.User)
                .Include(x => x.ClinikService)
                .Include(x => x.Calendar)
                .Where(x => x.Year == y && x.Month == m && x.Day == d)
                .OrderBy(x => x.StarteTimeMinute)
                .Select(x => new
                {
                    Appointment = x.Appointments.FirstOrDefault(y => y.Status != AppointmentStatus.NotPaidDeletedAuto
                && y.Status != AppointmentStatus.DeletedByAdmin && y.Status != AppointmentStatus.DeletedByUser),
                    //User = x.Appointments.FirstOrDefault(y => y.Status != AppointmentStatus.NotPaidDeletedAuto
                //&& y.Status != AppointmentStatus.DeletedByAdmin && y.Status != AppointmentStatus.DeletedByUser).User,
                    WorkTime = x
                })
                .ToListAsync();
            
            return Ok(Result<object>.Success(200, "عملیات با موفقیت انجام شد", res));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var res = await _context.WorkTimes.FirstOrDefaultAsync(x => x.Id == id);
            if(res == null)
                return NotFound();
            if(await _context.Appointments.AnyAsync(x => x.WorkTimeId == id))
                return BadRequest(Result<object>.Failure(-400, "برای این ساعت کاری در تاریخ مورد نظر حداقل یک نوبت ثبت شده است و قابلیت حذف ندارد"));

            _context.WorkTimes.Remove(res);
            await _context.SaveChangesAsync();
            return Ok(Result<object>.Success(200, "عملیات با موفقیت انجام شد", res));
        }
        
        [HttpPost]
        public async Task<IActionResult> Create(CreateDto dto)
        {
            var wts = await _context.WorkTimes.Where(x => x.Year == dto.Year && x.Month == dto.Month && x.Day == dto.Day).ToListAsync();
            var any = wts.Any(x => x.StarteTimeMinute <= dto.StartMinute
            && x.FinishTimeMinute > dto.StartMinute);
            var any2 = wts.Any(x => x.StarteTimeMinute < dto.FinishMinute
            && x.FinishTimeMinute >= dto.FinishMinute);

            var any3 = wts.Any(x => dto.StartMinute <= x.StarteTimeMinute
            && dto.FinishMinute > x.StarteTimeMinute);
            var any4 = wts.Any(x => dto.StartMinute < x.FinishTimeMinute
            && dto.FinishMinute >= x.FinishTimeMinute);

            if (any || any2 || any3 || any4)
                return BadRequest(Result<Unit>.Failure(-400, "ساعت انتخابی با ساعت خدمت دیگر تداخل دارد"));

            _context.WorkTimes.Add(new WorkTime
            {
                ClinikServiceId = dto.ClinikServiceId,
                FinishTimeMinute = dto.FinishMinute,
                StarteTimeMinute = dto.StartMinute,
                Day = dto.Day,
                Month = dto.Month,
                Year = dto.Year,
                Status = WorkTimeStatus.Free,
                UpdatedAt = DateTime.Now,
                
                Id = Guid.NewGuid().ToString(),
            });

            await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, "عملیات با موفقیت انجام شد"));
        }
    }    
}
