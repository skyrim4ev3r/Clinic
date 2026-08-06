using Application.Core;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace API.ActionFilters
{
    public class AdminCanManageAppointmentSettingsAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var httpContextAccessor = context.HttpContext.RequestServices.GetRequiredService<IHttpContextAccessor>();

            var id = httpContextAccessor
                .HttpContext.User.FindFirstValue("AAL");       

            if (id == null || id.Length < 7 || id[5]=='0')
            {
                context.Result = new BadRequestObjectResult(Result<string>.Failure(-400, "دسترسی غیر مجاز"));
                return;
            }           

            base.OnActionExecuting(context);
        }
    }
}