using Application.Core;
using Application.Interfaces.IAccessors;
using Application.Interfaces.IZarinPalServices;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;
using System.Data;

namespace API.Controllers.Users
{
    [ControllerName("Users: ZarinpalPayment")]
    [Route("Users/[controller]")]
    public class ZarinPalPaymentController : BaseApiController
    {
        private readonly DataContext _context;
        private readonly IUserAccessor _userAccessor;
        private readonly IZarinPalService _zarinPalService;
        string baseFrontUrl = "-";
        string baseBackUrl = "-";

        public ZarinPalPaymentController(DataContext context
            , IUserAccessor userAccessor,
            IZarinPalService zarinPalService)
        {
            _context = context;
            _userAccessor = userAccessor;
            _zarinPalService = zarinPalService;
        }

        [Authorize]
        [HttpPost("[action]/{orderId}")]
        public async Task<IActionResult> Connect(string orderId)
        {
            if (await _context.Payments.AnyAsync(x => x.OrderId == orderId))
                return BadRequest(Result<Unit>.Failure(-400, "سفارش قابلیت پرداخت  مجدد ندارد"));

            var order = await _context
                .Orders
                .Include(x => x.Appointments.Where(y => y.Status == Domain.AppointmentStatus.Active))
                .ThenInclude(x => x.WorkTime)
                .FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == _userAccessor.GetUserId());

            if (order == null || !order.Appointments.Any())
                return NotFound(Result<Unit>.Failure(-400, "کد سفارش معتبر نیست"));

            if (await _context.Appointments.AnyAsync(x => x.OrderId == orderId
            && (x.Status == Domain.AppointmentStatus.Paid || x.Status == Domain.AppointmentStatus.NotPaidDeletedAuto
            || x.Status == Domain.AppointmentStatus.Pending)))
                return BadRequest(Result<Unit>.Failure(-400, "سفارش قابلیت پرداخت ندارد"));

            var clinikServices = await _context.ClinikServices
                .AsNoTracking()
                .ToListAsync();

            long amount = 0;
            long fullAmount = 0;
            foreach (var appointment in order.Appointments)
            {
                var service = clinikServices.First(x => x.Id == appointment.WorkTime.ClinikServiceId);
                amount += service.AmountToPay;
                fullAmount += service.TotalMinutes;
                appointment.AmountToPay = service.AmountToPay;
                appointment.FullAmount = service.FullAmount;
            }
            if (amount < 2000)
                return BadRequest(Result<Unit>.Failure(-400, "قیمت این سفارش کمتر از حد مجاز است"));

            try
            {
                var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == _userAccessor.GetUserId());
                var fullName = user.FirstName + " " + user.LastName;
                var res = await _zarinPalService.Payment(amount, $"رزرو نوبت مطب، مراجعه کننده جناب آقای/خانم {fullName}", $"{baseBackUrl}/Users/ZarinpalPayment/Confirm?"
                        + $"&orderId={orderId}",
                        "", "");
                if (res.ResultCode != 200)
                    return BadRequest(Result<Unit>.Failure(-400, "مشکل اتصال به درگاه پرداخت"));
                order.Status = Domain.OrderStatus.Pending;
                foreach (var appointment in order.Appointments)
                {
                    appointment.Status = Domain.AppointmentStatus.Pending;
                    appointment.WorkTime.Status = Domain.WorkTimeStatus.Pending;
                }
                _context.Payments.Add(new Domain.Payment
                {
                    Id = Guid.NewGuid().ToString(),
                    OrderId = orderId,
                    PayAmount = amount,
                    FullAmount = fullAmount,
                    Authority = res.Authority,
                });
                await _context.SaveChangesAsync();
                return Ok(Result<string>.Success(200, "", res.GatewayUrl));
            }
            catch (DBConcurrencyException)
            {
                return BadRequest(Result<Unit>.Failure(-400, "مشکل همزمانی رخ داده است"));
            }
            catch (Exception)
            {
                return BadRequest(Result<Unit>.Failure(-400, "مشکل اتصال به درگاه پرداخت"));
            }
        }

        [HttpGet("[action]")]
        public async Task<IActionResult> Confirm([FromQuery] ConfirmDto dto)
        {
            var order = await _context.Orders
                .Include(x => x.Payment)
                .Include(x => x.Appointments.Where(y => y.Status == Domain.AppointmentStatus.Pending))
                .ThenInclude(x => x.WorkTime)
                .FirstOrDefaultAsync(x => x.Id == dto.OrderId);
            if (order == null || !order.Appointments.Any())
                return BadRequest(Result<Unit>.Failure(-400, "درخواست معتبر نیست"));

            if (await _context.Appointments.AnyAsync(x => x.OrderId == dto.OrderId
            && (x.Status == Domain.AppointmentStatus.Paid || x.Status == Domain.AppointmentStatus.NotPaidDeletedAuto
            || x.Status == Domain.AppointmentStatus.Active)))
                return BadRequest(Result<Unit>.Failure(-400, "درخواست معتبر نیست"));



            if (string.IsNullOrEmpty(order.Payment?.Authority) || !string.IsNullOrEmpty(order.Payment?.RefId)
                || !string.IsNullOrEmpty(order.Payment?.Error))
                return BadRequest(Result<Unit>.Failure(-400, "درخواست معتبر نیست"));

            try
            {
                var price = order.Payment.PayAmount;
                var authority = order.Payment.Authority;
                var res = await _zarinPalService.ConfirmPayment(price, authority);
                if (res.ResultCode == 200)
                {
                    order.Payment.IsSuccess = true;
                    order.Payment.RefId = res.RefId;
                    order.Status = Domain.OrderStatus.Paid;
                    foreach (var appointment in order.Appointments)
                    {
                        appointment.Status = Domain.AppointmentStatus.Paid;
                        appointment.WorkTime.Status = Domain.WorkTimeStatus.Paid;
                    }
                    await _context.SaveChangesAsync();

                    return Redirect($"{baseFrontUrl}/User/Payment/Confirm?paymentStatus=Success");
                }
                else if (res.ResultCode == -400)
                {
                    order.Status = Domain.OrderStatus.NotPaidAutoDeleted;
                    order.Payment.Error = res.ErrorMessage;
                    foreach (var appointment in order.Appointments)
                    {
                        appointment.Status = Domain.AppointmentStatus.NotPaidDeletedAuto;
                        appointment.WorkTime.Status = Domain.WorkTimeStatus.Free;
                    }

                    await _context.SaveChangesAsync();

                    return Redirect($"{baseFrontUrl}/User/Payment/Confirm?paymentStatus=Fail");
                }
                return Redirect($"{baseFrontUrl}/User/Payment/Confirm?paymentStatus=Unknown");
            }
            catch (DBConcurrencyException)
            {
                return Redirect($"{baseFrontUrl}/User/Payment/Confirm?paymentStatus=CuncurrencyException");
            }
            catch //(Exception ex)
            {
                return Redirect($"{baseFrontUrl}/User/Payment/Confirm?paymentStatus=Unknown");
            }
        }
        [HttpGet("[action]/{orderId}")]
        public async Task<IActionResult> Refresh(string orderId)
        {
            var order = await _context.Orders
                .Include(x => x.Payment)
                .Include(x => x.Appointments.Where(y => y.Status == Domain.AppointmentStatus.Pending))
                .ThenInclude(x => x.WorkTime)
                .FirstOrDefaultAsync(x => x.Id == orderId);
            if (order == null || order.Payment == null)
                return BadRequest(Result<string>.Failure(-400, "ایدی نامعتبر است"));

            if (string.IsNullOrEmpty(order.Payment.Authority) || order.Status != Domain.OrderStatus.Pending)
                return BadRequest(Result<string>.Failure(-400, "درخواست نامعتبر است"));

            if (!string.IsNullOrEmpty(order.Payment.RefId) || !string.IsNullOrEmpty(order.Payment.Error))
                return BadRequest(Result<string>.Failure(-400, "بسته قبلا به بانک ارجاع داده شده است"));
            try
            {
                var price = order.Payment.PayAmount;
                var authority = order.Payment.Authority;
                var res = await _zarinPalService.ConfirmPayment(price, authority);
                if (res.ResultCode == 200)
                {
                    order.Payment.IsSuccess = true;
                    order.Payment.RefId = res.RefId;
                    order.Status = Domain.OrderStatus.Paid;
                    foreach (var appointment in order.Appointments)
                    {
                        appointment.Status = Domain.AppointmentStatus.Paid;
                        appointment.WorkTime.Status = Domain.WorkTimeStatus.Paid;
                    }
                    await _context.SaveChangesAsync();

                    return Ok(Result<string>.Success(200,"پرداخت با موفقیت انجام شد"));
                }
                else if (res.ResultCode == -400)
                {
                    order.Status = Domain.OrderStatus.NotPaidAutoDeleted;
                    order.Payment.Error = res.ErrorMessage;
                    foreach (var appointment in order.Appointments)
                    {
                        appointment.Status = Domain.AppointmentStatus.NotPaidDeletedAuto;
                        appointment.WorkTime.Status = Domain.WorkTimeStatus.Free;
                    }

                    await _context.SaveChangesAsync();

                    return BadRequest(Result<string>.Failure(-400, "پرداخت انجام نشد"));
                }
                return BadRequest(Result<string>.Failure(-404, "خطای اتصال به بانک"));
            }
            catch (DBConcurrencyException)
            {
                return BadRequest(Result<string>.Failure(-404, "خطای در ذخیره سازی، لطفا مجدد تلاش کنید"));
            }
            catch (Exception ex)
            {
                return BadRequest(Result<object>.Success(-404, //ex.Message));
                "خطای نامشخص"));
            }
        }

    }
    public class ConfirmDto
    {
        public string OrderId { get; set; }
    }

    public class ConfirmTestDto
    {
        public long Amount { get; set; }
        public string Authority { get; set; }
    }
}
