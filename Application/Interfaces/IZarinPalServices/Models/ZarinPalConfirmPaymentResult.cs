using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IZarinPalServices.Models
{
    public class ZarinPalConfirmPaymentResult
    {
        public ZarinPalConfirmPaymentResult(int resultCode, string errorMessage, string refId)
        {
            ErrorMessage = errorMessage;
            RefId = refId;
            ResultCode = resultCode;
        }
        public int ResultCode { get; set; }
        public string RefId { get; set; }
        public string ErrorMessage { get; set; }
    }
}
