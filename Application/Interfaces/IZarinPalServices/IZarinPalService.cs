using Application.Interfaces.IZarinPalServices.Models;

namespace Application.Interfaces.IZarinPalServices
{
    public interface IZarinPalService
    {
        public Task<ZarinPalPaymentResult> Payment(long price, string description, string callBackUrl, string mobile, string email);
        public Task<ZarinPalConfirmPaymentResult> ConfirmPayment(long price, string authority);
    }
}
