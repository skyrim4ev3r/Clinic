using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ICaptchaServices
{
    public interface ICaptchaImageService
    {
        public string GenerateCaptchaImage(int width, int height, string captchaCode);
    }
}
