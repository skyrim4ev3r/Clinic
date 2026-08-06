using API.ActionFilters;
using Application.Core;
using Application.Core.AppPagedList;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: AdminAccessLevel")]
    [Route("Admins/[controller]")]
    [AdminCanManageAdmins]
    [Authorize(Roles = Roles.Admin)]
    public class AdminAccessLevelController : BaseApiController
    {
        private readonly DataContext _context;

        public AdminAccessLevelController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> Get(string userId)
        {
            var aal = await _context.AdminAccessLevels.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId);
            
            return Ok(Result<AdminAccessLevel>.Success(200, "عملیات با موفقیت انجام شد", aal));
        }

        [HttpPut]
        public async Task<IActionResult> Edit(AdminAccessLevelDto dto)
        {
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == dto.UserId);
            if(user == null)
                return NotFound();
            var c = await _context.AdminAccessLevels.FirstOrDefaultAsync(x => x.UserId == dto.UserId);
            if(c == null)
            {
                _context.AdminAccessLevels.Add(new AdminAccessLevel
                {
                    UserId = dto.UserId,
                    CanAccessAccounting = dto.CanAccessAccounting,
                    CanAccessReports = dto.CanAccessReports,
                    CanManageAdmins = dto.CanManageAdmins,
                    CanManageAppointments = dto.CanManageAppointments,
                    CanManageAppointmentSettings = dto.CanManageAppointmentSettings,
                    CanManageCustomers = dto.CanManageCustomers,
                    CanManageServices = dto.CanManageServices,                    
                });
            }
            else
            {
                c.CanManageAdmins = dto.CanManageAdmins;
                c.CanManageCustomers = dto.CanManageCustomers;
                c.CanManageServices = dto.CanManageServices;
                c.CanManageAppointments = dto.CanManageAppointments;
                c.CanManageAppointmentSettings = dto.CanManageAppointmentSettings;
                c.CanAccessAccounting = dto.CanAccessAccounting;
                c.CanAccessReports = dto.CanAccessReports;
            }
            await _context.SaveChangesAsync();
            return Ok(Result<PagedList<string>>.Success(200, "عملیات با موفقیت انجام شد"));
        }
    }
    public class AdminAccessLevelDto
    {
        public string UserId { get; set; }
        public bool CanManageAdmins { get; set; }
        public bool CanManageCustomers { get; set; }
        public bool CanManageAppointments { get; set; }
        public bool CanManageServices { get; set; }
        public bool CanAccessReports { get; set; }
        public bool CanManageAppointmentSettings { get; set; }
        public bool CanAccessAccounting { get; set; }
    }
}
