using Application.Core;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: DateTime")]
    [Route("Publics/[controller]")]
    public class DateTimeController : BaseApiController
    {
        [HttpGet("[action]")]
        public IActionResult GetCurrentDate()
        {
            return Ok(Result<DateTime>.Success(200, "اطلاعات با موفقیت بارگذاری شد", DateTime.Now));
        }
    }
}