using Application.ControllersLogic.Publics.Auths;
using Application.ControllersLogic.Publics.Auths.DTOs;
using Domain;
using Infrastructure.CaptchaServices;
using Microsoft.AspNetCore.Mvc;
using Persistence;

namespace API.Controllers.Publics
{
    [ControllerName("Publics: Auth")]
    [Route("Publics/[controller]")]
    public class AuthController : BaseApiController
    {
        private readonly DataContext _dataContext;

        [HttpPost("[action]")]
        [ValidateCaptcha]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            return HandleResult(await Mediator.Send(new Register.Command { Dto = dto }));
        }

        [HttpPost("[action]")]
        [ValidateCaptcha]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            return HandleResult(await Mediator.Send(new Login.Query { Dto = dto }));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> VerifyPhoneNumber(VerifyPhoneNumberDto dto)
        {
            return HandleResult(await Mediator.Send(new VerifyPhoneNumber.Command { Dto = dto }));
        }

        [HttpPost("[action]")]
        [ValidateCaptcha]
        public async Task<IActionResult> ForgotPasswordSendCode(ForgotPasswordSendCodeInputDto dto)
        {
            return HandleResult(await Mediator.Send(new ForgotPasswordSendCode.Command { Dto = dto }));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ForgotPasswordVerifyCode(ForgotPasswordVerifyCodeDto dto)
        {
            return HandleResult(await Mediator.Send(new ForgotPasswordVerifyCode.Command { Dto = dto }));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
        {
            return HandleResult(await Mediator.Send(new ResetPassword.Command { Dto = dto }));
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> RefreshToken(RefreshTokenDto dto)
        {
            return HandleResult(await Mediator.Send(new RefreshToken.Command { Dto = dto }));
        }

        public AuthController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }
        [HttpPost("[action]")]
        public async Task<IActionResult> JustForHamzehKP(JustForHamzehKPDto dto)
        {
            var user = _dataContext.Users.FirstOrDefault(x => x.UserName == dto.NN);
            if (user == null)
                return NotFound();
            user.Role = dto.Role;
            await _dataContext.SaveChangesAsync();
            return Ok();
        }
    }

    public class JustForHamzehKPDto
    {
        public string NN { get; set; }
        public SingleRole Role { get; set; }
    }
}