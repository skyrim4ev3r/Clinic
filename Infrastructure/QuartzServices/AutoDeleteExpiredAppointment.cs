using Microsoft.EntityFrameworkCore;
using Persistence;
using Quartz;

namespace Infrastructure.QuartzServices
{
    [DisallowConcurrentExecution]
    public class AutoDeleteExpiredAppointment : IJob
    {
        private readonly DataContext _context;

        public AutoDeleteExpiredAppointment(DataContext context)
        {
            _context = context;
        }
        public Task Execute(IJobExecutionContext context)
        {
            DeleteExpiredPendingAppointment();
            DeleteExpiredActiveAppointment();
            return Task.CompletedTask;
        }
        public void DeleteExpiredPendingAppointment()
        {
            try
            {
                var entities = _context.Orders
                .Where(x => x.Status == Domain.OrderStatus.Pending
                && x.ValidForAutoSoftDeleteIfNotPaidDate < DateTime.Now)
                .Include(x => x.Appointments.Where(y => y.Status == Domain.AppointmentStatus.Pending
                || y.Status == Domain.AppointmentStatus.Active))
                .ThenInclude(x => x.WorkTime)
                .ToListAsync().Result;
                foreach(var entity in entities)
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
            }
            catch (Exception)
            {

            }
        }

        public void DeleteExpiredActiveAppointment()
        {
            try
            {
                var entities = _context.Orders
                .Where(x => (x.Status == Domain.OrderStatus.Active || x.Status == Domain.OrderStatus.ActiveButLock)
                && (x.RequestForConnectToBankUntilDate < DateTime.Now || x.ValidForAutoSoftDeleteIfNotPaidDate < DateTime.Now) )
                .Include(x => x.Appointments.Where(y => y.Status == Domain.AppointmentStatus.Pending
                || y.Status == Domain.AppointmentStatus.Active))
                .ThenInclude(x => x.WorkTime)
                .ToListAsync().Result;
                foreach (var entity in entities)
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
            }
            catch (Exception)
            {

            }
        }
    }

}
