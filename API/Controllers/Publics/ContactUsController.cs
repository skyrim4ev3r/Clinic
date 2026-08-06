using Application.Core;
using Domain;
using Infrastructure.CaptchaServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: ContactUs")]
    [Route("Publics/[controller]")]
    public class ContactUsController : BaseApiController
    {
        private readonly DataContext _context;

        public ContactUsController(DataContext context)
        {
            _context = context;
        }
        [ValidateCaptcha]
        [HttpPost("[action]")]
        public async Task<IActionResult> Create(ContactUs dto)
        {
            dto.Id = Guid.NewGuid().ToString();
            _context.ContactUsTb.Add(dto);
            dto.CreatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(Result<object>.Success(200, "اطلاعات با موفقیت ثبت شد"));
        }

        

    }
}