using Application.Interfaces.IZarinPalServices;
using Application.Interfaces.IZarinPalServices.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace Infrastructure.ZarinPalServices
{
    public class ZarinPalService : IZarinPalService
    {
        private readonly string _merchant = "6a2af854-e21e-11e9-9e6d-000c295eb8fc";
        public async Task<ZarinPalPaymentResult> Payment(long price, string description, string callBackUrl, string mobile, string email)
        {
            try
            {
                using var client = new HttpClient();
                var parameters = new RequestParameters(_merchant, $"{price}", description, callBackUrl, mobile, email);

                var json = JsonConvert.SerializeObject(parameters);

                HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(URLs.requestUrl, content);

                string responseBody = await response.Content.ReadAsStringAsync();

                JObject jo = JObject.Parse(responseBody);
                string errorscode = jo["errors"].ToString();

                JObject jodata = JObject.Parse(responseBody);
                string dataauth = jodata["data"].ToString();

                if (dataauth != "[]")
                {
                    var authority = jodata["data"]["authority"].ToString();

                    string gatewayUrl = URLs.gateWayUrl + authority;
                    return new ZarinPalPaymentResult(200, gatewayUrl, authority);
                }
                else
                {
                    return new ZarinPalPaymentResult(-400, "error " + errorscode);
                }
            }
            catch //(Exception ex)
            {
                return new ZarinPalPaymentResult(-1400, "مشکل اتصال به بانک");
            }
        }
        public async Task<ZarinPalConfirmPaymentResult> ConfirmPayment(long price, string authority)
        {
            try
            {
                var parameters = new VerifyParameters
                {
                    amount = $"{price}",
                    authority = authority,
                    merchant_id = _merchant
                };

                using (var client = new HttpClient())
                {

                    var json = JsonConvert.SerializeObject(parameters);

                    HttpContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(URLs.verifyUrl, content);

                    string responseBody = await response.Content.ReadAsStringAsync();

                    JObject jodata = JObject.Parse(responseBody);

                    string data = jodata["data"].ToString();

                    JObject jo = JObject.Parse(responseBody);

                    string errors = jo["errors"].ToString();

                    if (data != "[]")
                    {
                        string refid = jodata["data"]["ref_id"].ToString();
                        return new ZarinPalConfirmPaymentResult(200, string.Empty, refid);
                    }
                    else if (errors != "[]")
                    {
                        string errorscode = jo["errors"]["code"].ToString();
                        return new ZarinPalConfirmPaymentResult(-400, errorscode, string.Empty);

                    }
                    else
                        return new ZarinPalConfirmPaymentResult(-1400, "مشکل اتصال به بانک", string.Empty);
                }
            }
            catch //(Exception ex)
            {
                return new ZarinPalConfirmPaymentResult(-1400, "مشکل اتصال به بانک", string.Empty);
            }
        }
    }
}
