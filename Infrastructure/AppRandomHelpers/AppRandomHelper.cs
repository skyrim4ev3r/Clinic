using Application.Interfaces.IAppRandomHelpers;

namespace Infrastructure.AppRandomHelpers
{
    public class AppRandomHelper : IAppRandomHelper
    {
        public string GetRandomString(int len)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var stringChars = new char[len];
            var random = new Random();

            for (int i = 0; i < stringChars.Length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }
            var str = new String(stringChars);
            return str.ToString();
        }
    }
}
