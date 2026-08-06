using Application.Interfaces.IAccessors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Security.Claims;

namespace API.ActionFilters
{
    public class AutoSoftDeleteExpiredActiveOrderAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var _userAccessor = context.HttpContext.RequestServices.GetRequiredService<IUserAccessor>();
            var _context = context.HttpContext.RequestServices.GetRequiredService<DataContext>();

            var entity = _context.Orders
                .Where(x => x.UserId == _userAccessor.GetUserId()
                && x.Status == Domain.OrderStatus.Active
                && x.RequestForConnectToBankUntilDate < DateTime.Now)
                .Include(x => x.Appointments.Where(y => y.Status == Domain.AppointmentStatus.Active))
                .ThenInclude(x => x.WorkTime)
                .FirstOrDefaultAsync().Result;
            if (entity != null)
            {
                entity.Status = Domain.OrderStatus.NotPaidAutoDeleted;
                entity.UpdatedAt = DateTime.Now;
                foreach (var appointment in entity.Appointments)
                {
                    appointment.Status = Domain.AppointmentStatus.NotPaidDeletedAuto;
                    appointment.UpdatedAt = DateTime.Now;
                    appointment.WorkTime.UpdatedAt = DateTime.Now;
                    appointment.WorkTime.Status = Domain.WorkTimeStatus.Free;
                }
            }
            _context.SaveChangesAsync().Wait();
            _context.ChangeTracker.Clear();
            base.OnActionExecuting(context);
        }
    }
}