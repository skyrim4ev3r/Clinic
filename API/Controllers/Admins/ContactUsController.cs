using Application.Core;
using Domain;
using Infrastructure.CaptchaServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: ContactUs")]
    [Authorize(Roles = Roles.Admin)]
    [Route("Admins/[controller]")]
    public class ContactUsController : BaseApiController
    {
        private readonly DataContext _context;

        public ContactUsController(DataContext context)
        {
            _context = context;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> List()
        {
            var item = await _context.ContactUsTb.OrderByDescending(x => x.CreatedAt).Take(200).ToListAsync();
            return Ok(Result<object>.Success(200, "", item));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var item = await _context.ContactUsTb.FirstOrDefaultAsync(x => x.Id == id);
            if(item == null) 
                return NotFound();
            _context.ContactUsTb.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(Result<object>.Success(200, "", item));
        }

    }
}