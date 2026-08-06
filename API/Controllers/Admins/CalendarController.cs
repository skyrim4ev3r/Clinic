using API.ActionFilters;
using Application.ControllersLogic.Admins.Calendars.DTOs;
using Application.Core;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Globalization;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: Calendar")]
    [Route("Admins/[controller]")]
    [Authorize(Roles = Roles.Admin)]
    [AdminCanManageAppointmentSettings]
    public class CalendarController : BaseApiController
    {
        private readonly DataContext _context;

        public CalendarController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> ListCurrentYearsInDb()
        {
            var items = await _context.Calendars
                .GroupBy(x => x.Year)
                .Select(x => new
                {
                    Year = x.Key,
                })
                .OrderBy(x => x.Year)
                .ToListAsync();

            return Ok(Result<object>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }

        [HttpGet("[action]/{year}")]
        public async Task<IActionResult> ListMonthAndDay(int year)
        {
            var items = await _context.Calendars
                .Where(c => c.Year == year)
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ThenBy(x => x.Day)
                .ToListAsync();

            return Ok(Result<List<Domain.Calendar>>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> CreateYearWithCurrentPlan(CreateDto dto)
        {
            //PersianCalendar p = new PersianCalendar();
            //p.ToDateTime(1400,12,4,1,1,1,1);
            var ds = await _context.DefaultSchedules.ToListAsync();
            if (ds == null)
                return BadRequest(Result<Unit>.Failure(-400, "لطفا ابتدا برنامه پیش فرض را درست کنید"));
            PersianCalendar p = new PersianCalendar();

            if (await _context.Calendars.AnyAsync(x => x.Year == dto.Year))
                return BadRequest(Result<Unit>.Failure(-400,"این سال قبلا اضافه شده است"));
            if (dto.Calendars.Count != 365 && dto.Calendars.Count != 366)
                return BadRequest(Result<Unit>.Failure(-400, "تعداد روز هر سال باید 365 یا 366 روز باشد"));
            try
            {               
                foreach(var item in dto.Calendars)
                {
                    p.ToDateTime(dto.Year, item.Month, item.Day, 1, 1, 1, 1);
                    _context.Calendars.Add(new Domain.Calendar
                    {
                        Day = item.Day,
                        Month = item.Month,
                        IsAvaiable = item.IsAvaiable,
                        Year = dto.Year,
                    });

                    foreach(var entity in ds)
                    {
                        _context.WorkTimes.Add(new Domain.WorkTime
                        {
                            ClinikServiceId = entity.ClinikServiceId,
                            Month = item.Month,
                            Year = dto.Year,
                            Day = item.Day,
                            Status = Domain.WorkTimeStatus.Free,
                            FinishTimeMinute = entity.FinishMinute,
                            StarteTimeMinute = entity.StartMinute,
                            UpdatedAt = DateTime.Now,
                            Id = Guid.NewGuid().ToString(),
                        });
                    }
                }
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                return BadRequest(Result<Unit>.Failure(-400, "فرمت اطلاعات ورودی اشتباه است"));
            }



            return Ok(Result<Unit>.Success(200, "سال با موفقیت اضافه شد"));
        }

        [HttpPut("[action]/{year}/{month}/{day}")]
        public async Task<IActionResult> ChangeIsAvaiable(int year, int month, int day)
        {
            var e = await _context.Calendars.FirstOrDefaultAsync(x => x.Year == year
            && x.Month == month && x.Day == day);

            if (e == null)
                return NotFound();
            e.IsAvaiable = !e.IsAvaiable;
            await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, ""));
        }

    }
}