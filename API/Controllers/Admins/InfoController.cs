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
    [ControllerName("Admins: Info")]
    [Route("Admins/[controller]")]
    //[AdminCanAccessAccounting]
    [Authorize(Roles = Roles.Admin)]
    public class InfoController : BaseApiController
    {
        private readonly DataContext _context;

        public InfoController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var t = new
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalUsersAppointments = await _context.WorkTimes.Where(x => x.Status == WorkTimeStatus.Paid).CountAsync(),
                TotalServiceCount = await _context.ClinikServices.CountAsync()
            };
            
            return Ok(Result<object>.Success(200, "عملیات با موفقیت انجام شد", t));
        }
    }    
}
