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
    [ControllerName("Admins: Accounting")]
    [Route("Admins/[controller]")]
    [AdminCanAccessAccounting]
    [Authorize(Roles = Roles.Admin)]
    public class AccountingController : BaseApiController
    {
        private readonly DataContext _context;

        public AccountingController(DataContext context)
        {
            _context = context;
        }

        [HttpPost("[action]/{y1}/{m1}/{d1}/{y2}/{m2}/{d2}")]
        public async Task<IActionResult> List(int y1, int m1, int d1, int y2, int m2, int d2)
        {
            var res = await _context.ClinikServices.Select(x => new
            {
                x.Title,
                TotalPaidCount = x.WorkTimes.Where(y => y.Year >= y1 && y.Year <= y2
                && y.Month >= m1 && y.Month <= m2 && y.Day >= d1 && y.Day <= d2 && y.Status == WorkTimeStatus.Paid).Count(),
                TotalFreeCount = x.WorkTimes.Where(y => y.Status == WorkTimeStatus.Free && y.Calendar.IsAvaiable == true).Count(),
                TotalCount = x.WorkTimes.Where(y => y.Calendar.IsAvaiable == true).Count(),
                TotalPaidAmount = _context.Appointments.Where(z => z.Status == AppointmentStatus.Paid && z.WorkTime.ClinikService.Id == x.Id).Sum(e => e.AmountToPay),
                TotalFullAmount = 0,
                TotalCustomPayment = _context.CustomPayments.Where(z => z.Appointment.Status == AppointmentStatus.Paid &&
                z.Appointment.WorkTime.ClinikService.Id == x.Id && z.IsDeleted == false).Sum(e => e.Amount)
            }).ToListAsync();
            
            return Ok(Result<object>.Success(200, "عملیات با موفقیت انجام شد", res));
        }
    }    
}
