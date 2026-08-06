using Application.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: Calendar")]
    [Route("Publics/[controller]")]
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

        [HttpPost("[action]/{year}")]
        public async Task<IActionResult> ListMonthAndDay(int year, ListFilterDto dto)
        {
            var query = _context.Calendars
                .Where(c => c.Year == year)
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ThenBy(x => x.Day)
                .AsQueryable();
            var itesm = dto.ClinikServiceIds.Distinct();
            if (itesm.Count() > 200)
            {
                return BadRequest(Result<int>.Failure(-400, "تعداد فیلتر ورودی بیش از حد مجاز است"));
            }
            foreach (var id in itesm)
            {
                if (!string.IsNullOrWhiteSpace(id))
                    query = query.Where(x => x.WorkTimes
                    .Any(y => y.ClinikServiceId == id 
                    && y.Status == Domain.WorkTimeStatus.Free 
                    && y.Calendar.IsAvaiable));
            }
            var items = await query
                .ToListAsync();

            return Ok(Result<List<Domain.Calendar>>.Success(200, "اطلاعات با موفقیت بارگذاری شد", items));
        }

    }

    public class ListFilterDto
    {
        public IList<string> ClinikServiceIds { get; set; }
    }
}