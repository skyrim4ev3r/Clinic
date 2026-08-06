using API.ActionFilters;
using Application.ControllersLogic.Admins.ClinikServices.DTOs;
using Application.Core;
using Application.Interfaces.IAccessors;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: ClinikService")]
    [Route("Admins/[controller]")]
    [AdminCanManageServices]
    [Authorize(Roles = Roles.Admin)]
    public class ClinikServiceController : BaseApiController
    {
        private readonly DataContext _context;

        public ClinikServiceController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> List()
        {
            var items = await _context.ClinikServices
                .OrderBy(x => x.Index)
                .ToListAsync();

            return Ok(Result<List<ClinikService>>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateDto dto)
        {
            var index = await _context.ClinikServices.MaxAsync(x => (int?)x.Index) ?? 0;
            _context.ClinikServices.Add(new ClinikService
            {
                Id = Guid.NewGuid().ToString(),
                Index = index + 1,
                Title = dto.Title,
                AmountToPay = dto.AmountToPay,
                FullAmount = dto.FullAmount,
                IsHidden = dto.IsHidden,
                TotalMinutes = dto.TotalMinutes,
            });

            var items = await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, "اطلاعات با موفقیت ثبت شد"));
        }

        [HttpPut]
        public async Task<IActionResult> Edit(EditDto dto)
        {
            var e = await _context.ClinikServices.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (e == null)
                return BadRequest(Result<Unit>.Failure(-404, "شناسه معتبر نیست"));
            e.Title = dto.Title;
            e.AmountToPay = dto.AmountToPay;
            e.FullAmount = dto.FullAmount;
            e.IsHidden = dto.IsHidden;
            e.TotalMinutes = dto.TotalMinutes;
            
            await _context.SaveChangesAsync();

            return Ok(Result<Unit>.Success(200, "اطلاعات با موفقیت ویرایش شد"));
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> Swap(SwapDto dto)
        {
            var f = await _context.ClinikServices.FirstOrDefaultAsync(x => x.Id == dto.FirstId);
            var s = await _context.ClinikServices.FirstOrDefaultAsync(x => x.Id == dto.SecondId);
            if (f == null || s == null)
                return BadRequest(Result<Unit>.Failure(-404, "شناسه معتبر نیست"));
            var tmp = f.Index;
            f.Index = s.Index;
            s.Index = tmp;
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var e = await _context.ClinikServices.FirstOrDefaultAsync(x => x.Id == id);

            if (await _context.WorkTimes.AnyAsync(x => x.ClinikServiceId == id))
            {
                return BadRequest(Result<Unit>.Failure(-400, "حداقل یک نوبت با این سرویس ثبت شده است"));
            }

            if (await _context.DefaultSchedules.AnyAsync(x => x.ClinikServiceId == id))
            {
                return BadRequest(Result<Unit>.Failure(-400,"این سرویس در برنامه فعلی موجود است"));
            }

            var x = DateTime.Now.Date;

            _context.ClinikServices.Remove(e);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}