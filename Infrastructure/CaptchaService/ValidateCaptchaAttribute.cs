using Application.Core;
using Application.Interfaces.ICaptchaServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.CaptchaServices
{
    public class ValidateCaptchaAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            string captchaCode = context.HttpContext.Request.Headers["CaptchaCode"];
            string captchaCodeId = context.HttpContext.Request.Headers["CaptchaCodeId"];            

            if (string.IsNullOrEmpty(captchaCode) || string.IsNullOrEmpty(captchaCodeId))
            {
                context.Result = new BadRequestObjectResult(Result<string>
                    .Failure(-1250, "کد امنیتی اجباری است"));
                return;
            }

            var service = context.HttpContext.RequestServices.GetRequiredService<ICaptchaService>();

            var validationResult = service.ValidateCaptchaCode(captchaCode, captchaCodeId);

            if (!validationResult)
            {
                context.Result = new BadRequestObjectResult(Result<string>
                .Failure(-1250, "کد امنیتی مطابقت ندارد"));
                return;
            }

            base.OnActionExecuting(context);
        }
    }
}