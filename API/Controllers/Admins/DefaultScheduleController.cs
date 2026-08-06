using API.ActionFilters;
using Application.ControllersLogic.Admins.DefaultSchedules.DTOs;
using Application.Core;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: DefaultSchedule")]
    [Route("Admins/[controller]")]
    [AdminCanManageAppointmentSettings]
    [Authorize(Roles = Roles.Admin)]
    public class DefaultScheduleController : BaseApiController
    {
        private readonly DataContext _context;

        public DefaultScheduleController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> List()
        {
            var items = await _context.DefaultSchedules
                .OrderBy(x => x.StartMinute)
                .Include(x => x.ClinikService)
                .ToListAsync();

            return Ok(Result<List<DefaultSchedule>>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDto dto)
        {
            var any = await _context.DefaultSchedules.AnyAsync(x => x.StartMinute <= dto.StartMinute
            && x.FinishMinute > dto.StartMinute);
            var any2 = await _context.DefaultSchedules.AnyAsync(x => x.StartMinute < dto.FinishMinute
            && x.FinishMinute >= dto.FinishMinute);

            var any3 = await _context.DefaultSchedules.AnyAsync(x => dto.StartMinute <= x.StartMinute
            && dto.FinishMinute > x.StartMinute);
            var any4 = await _context.DefaultSchedules.AnyAsync(x => dto.StartMinute < x.FinishMinute
            && dto.FinishMinute >= x.FinishMinute);

            if (any || any2 || any3 || any4)
                return BadRequest(Result<Unit>.Failure(-400, "ساعت انتخابی با ساعت خدمت دیگر تداخل دارد"));

            _context.DefaultSchedules.Add(new DefaultSchedule
            {
                ClinikServiceId = dto.ClinikServiceId,
                FinishMinute = dto.FinishMinute,
                StartMinute = dto.StartMinute,
                Id = Guid.NewGuid().ToString(),
            });

            await _context.SaveChangesAsync();

            return Ok(Result<List<Domain.Calendar>>.Success(200, ""));
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var x = await _context.DefaultSchedules.FirstOrDefaultAsync(x => x.Id == id);
            if (x == null)
                return NotFound();
            _context.Remove(x);
            await _context.SaveChangesAsync();

            return Ok(Result<List<Domain.Calendar>>.Success(200, ""));
        }

    }
}