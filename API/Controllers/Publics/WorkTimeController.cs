using Application.Core;
using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: WorkTime")]
    [Route("Publics/[controller]")]
    public class WorkTimeController : BaseApiController
    {
        private readonly DataContext _context;

        public WorkTimeController(DataContext context)
        {
            _context = context;
        }

        [HttpGet("[action]/{year}/{month}/{day}")]
        public async Task<IActionResult> List(int year, int month, int day)
        {
            var items = await _context.WorkTimes
                .Where(x => x.Year == year && x.Month == month && x.Day == day && x.Calendar.IsAvaiable == true
                && x.Calendar.IsAvaiable == true && x.ClinikService.IsHidden == false)
                .Include(x => x.Calendar)
                .Include(x => x.ClinikService)
                .ToListAsync();
            return Ok(Result<List<WorkTime>>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }
    }
}