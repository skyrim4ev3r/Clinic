using Application.Interfaces.ISmsServices;

namespace Infrastructure.SmsServices
{
    public class SmsSettings : ISmsSettings
    {
        public string ApiKey { get; set; }
        public string DefaultSenderLine { get; set; }
    }
}
