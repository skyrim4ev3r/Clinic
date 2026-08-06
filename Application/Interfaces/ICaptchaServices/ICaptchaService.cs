using Application.Interfaces.ICaptchaServices.Models;

namespace Application.Interfaces.ICaptchaServices
{
    public interface ICaptchaService
    {
        CaptchaResult GenerateCaptcha(int width, int height);
        bool ValidateCaptchaCode(string code, string codeId);
    }
}
