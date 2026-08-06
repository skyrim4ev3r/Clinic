using Application.Interfaces.ICaptchaServices;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: Captcha")]
    [Route("Publics/[controller]")]
    public class CaptchaController : BaseApiController
    {
        private readonly ICaptchaService _captchaService;

        public CaptchaController(ICaptchaService captchaService)
        {
            _captchaService = captchaService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_captchaService.GenerateCaptcha(300,48));
        }
    }
}
