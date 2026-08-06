using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Interfaces.IZarinPalServices.Models
{
    internal class URLs
    {
        public const String gateWayUrl = "https://www.zarinpal.com/pg/StartPay/";
        public const String testgateWayUrl = "https://sandbox.zarinpal.com/pg/StartPay/";
        public const String requestUrl = "https://api.zarinpal.com/pg/v4/payment/request.json";
        public const String testrequestUrl = "https://api.sandbox.zarinpal.com/pg/v4/payment/request.json";
        public const String verifyUrl = "https://api.zarinpal.com/pg/v4/payment/verify.json";
        public const String testverifyUrl = "https://api.sandbox.zarinpal.com/pg/v4/payment/verify.json";
    }
}
