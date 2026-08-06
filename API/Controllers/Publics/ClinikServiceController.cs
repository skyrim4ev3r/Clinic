using Application.ControllersLogic.Admins.ClinikServices.DTOs;
using Application.ControllersLogic.Users.DTOs;
using Application.Core;
using Application.Interfaces.IAccessors;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: ClinikService")]
    [Route("Publics/[controller]")]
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
                .Where(x => x.IsHidden == false)
                .ToListAsync();

            return Ok(Result<List<ClinikService>>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }
    }
}