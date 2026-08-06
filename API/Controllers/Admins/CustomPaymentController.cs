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
using Application.ControllersLogic.Admins.CustomPayments.DTOs;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: CustomPayment")]
    [Route("Admins/[controller]")]
    [AdminCanAccessAccounting]
    [Authorize(Roles = Roles.Admin)]
    public class CustomPaymentController : BaseApiController
    {
        private readonly DataContext _context;

        public CustomPaymentController(DataContext context)
        {
            _context = context;
        }
        [HttpPost("{appointmentId}")]
        public async Task<IActionResult> Create(string appointmentId, CreateDto dto)
        {
            var res = await _context.Appointments.AnyAsync(x => x.Id == appointmentId);

            if (!res)
                return BadRequest(Result<Unit>.Success(-400, "نوبت یافت نیست"));

            _context.CustomPayments.Add(new CustomPayment
            {
                Id = Guid.NewGuid().ToString(),
                Amount = dto.Amount,
                AppointmentId = appointmentId,
                Description = dto.Description,
                CreatedAt = DateTime.Now,
                IsDeleted = false
            });
            await _context.SaveChangesAsync();
            return Ok(Result<Unit>.Success(200,"اطلاعات پرداخت اضافه شد"));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var res = await _context.CustomPayments.FirstOrDefaultAsync(x => x.Id == id);

            if (res == null)
                return BadRequest(Result<Unit>.Success(-400, "شناسه معتبر نیست"));

            //res.IsDeleted = true;
            _context.Remove(res);
            await _context.SaveChangesAsync();
            return Ok(Result<Unit>.Success(200, "اطلاعات پرداخت حذف شد"));
        }
    }    
}
