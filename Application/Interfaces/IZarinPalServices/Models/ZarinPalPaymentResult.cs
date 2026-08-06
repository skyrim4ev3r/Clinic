using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IZarinPalServices.Models
{
    public class ZarinPalPaymentResult
    {
        public ZarinPalPaymentResult(int resultCode, string errorMessage)
        {
            ResultCode = resultCode;
            ErrorMessage = errorMessage;
            GatewayUrl = string.Empty;
            Authority = string.Empty;
        }
        public ZarinPalPaymentResult(int resultCode, string gatewayUrl, string authority)
        {
            GatewayUrl = gatewayUrl;
            ResultCode = resultCode;
            Authority = authority;
            ErrorMessage = string.Empty;
        }
        public int ResultCode { get; set; }
        public string GatewayUrl { get; set; }
        public string Authority { get; set; }
        public string ErrorMessage { get; set; }
    }
}
