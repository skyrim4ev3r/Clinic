using Application.Interfaces.ICaptchaServices;
using Application.Interfaces.ICaptchaServices.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace API.Services.CaptchaService.Services
{
    public class CaptchaService : ICaptchaService
    {
        private readonly IMemoryCache _cache;

        public CaptchaService(IMemoryCache cache )
        {
            _cache = cache;
        }

        public CaptchaResult GenerateCaptcha(int width, int height)
        {
            var code = GenerateCode();
            var captchaImg = GenerateCaptchaImage(width, height, code.ToString());

            var captchaCode = new CaptchaCode
            {
                Code = code,
                ExpireAt = DateTime.Now.AddMinutes(10),
                Id = Guid.NewGuid().ToString(),
            };
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                    .SetSlidingExpiration(TimeSpan.FromSeconds(60))
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(3600))
                    .SetPriority(CacheItemPriority.Normal)
                    .SetSize(1024);

            _cache.Set(captchaCode.Id, captchaCode, cacheEntryOptions);
            
            return new CaptchaResult
            {
                CaptchaCodeId = captchaCode.Id,
                CaptchaImage = captchaImg
            };
        }
        private string GenerateCode()
        {
            var rand = new Random();
            var code = rand.Next(100000, 999999);
            return code.ToString();
        }
        public bool ValidateCaptchaCode(string code, string codeId)
        {
            try
            {
                if (_cache.TryGetValue(codeId, out CaptchaCode captchaCode))
                {
                    _cache.Remove(codeId);
                    if (captchaCode.Code == code)
                        return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private string GenerateCaptchaImage(int width, int height, string captchaCode)
        {
            //https://medium.com/agile-content-teamwork/captcha-generator-with-sixlabors-libs-on-net-core-3-c0d2600b01d5
            //SixLabors.ImageSharp.Image
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {

                using (var baseMap = new Bitmap(width, height))
                using (var graph = Graphics.FromImage(baseMap))
                {
                    var rand = new Random();

                    graph.Clear(GetRandomLightColor());

                    DrawCaptchaCode();
                    DrawDisorderLine();
                    AdjustRippleEffect();

                    var memoryStream = new MemoryStream();

                    baseMap.Save(memoryStream, ImageFormat.Png);

                    var res = memoryStream.ToArray();

                    return Convert.ToBase64String(res);

                    int GetFontSize(int imageWidth, int captchaCodeCount)
                    {
                        var averageSize = imageWidth / captchaCodeCount;

                        return Convert.ToInt32(averageSize);
                    }

                    Color GetRandomDeepColor()
                    {
                        const int redLow = 160;
                        const int greenLow = 100;
                        const int blueLow = 160;
                        return Color.FromArgb(rand.Next(redLow), rand.Next(greenLow), rand.Next(blueLow));
                    }

                    Color GetRandomLightColor()
                    {
                        const int low = 180;
                        const int high = 255;

                        var nRend = rand.Next(high) % (high - low) + low;
                        var nGreen = rand.Next(high) % (high - low) + low;
                        var nBlue = rand.Next(high) % (high - low) + low;

                        return Color.FromArgb(nRend, nGreen, nBlue);
                    }

                    void DrawCaptchaCode()
                    {
                        var fontBrush = new SolidBrush(Color.Black);
                        var fontSize = GetFontSize(width, captchaCode.Length);
                        var font = new Font(FontFamily.GenericSerif, fontSize, FontStyle.Bold, GraphicsUnit.Pixel);

                        for (int i = 0; i < captchaCode.Length; i++)
                        {
                            fontBrush.Color = GetRandomDeepColor();

                            var shiftPx = fontSize / 6;

                            float x = i * fontSize + rand.Next(-shiftPx, shiftPx) + rand.Next(-shiftPx, shiftPx);
                            var maxY = height - fontSize;

                            if (maxY < 0)
                            {
                                maxY = 0;
                            }

                            float y = rand.Next(0, maxY);

                            graph.DrawString(captchaCode[i].ToString(), font, fontBrush, x, y);
                        }
                    }

                    void DrawDisorderLine()
                    {
                        var linePen = new Pen(new SolidBrush(Color.Black), 3);

                        for (int i = 0; i < rand.Next(3, 5); i++)
                        {
                            linePen.Color = GetRandomDeepColor();

                            var startPoint = new Point(rand.Next(0, width), rand.Next(0, height));
                            var endPoint = new Point(rand.Next(0, width), rand.Next(0, height));
                            graph.DrawLine(linePen, startPoint, endPoint);
                        }
                    }

                    void AdjustRippleEffect()
                    {
                        const short nWave = 6;
                        var nWidth = baseMap.Width;
                        var nHeight = baseMap.Height;

                        var pt = new Point[nWidth, nHeight];

                        for (int x = 0; x < nWidth; ++x)
                        {
                            for (int y = 0; y < nHeight; ++y)
                            {
                                var xo = nWave * Math.Sin(2.0 * 3.1415 * y / 128.0);
                                var yo = nWave * Math.Cos(2.0 * 3.1415 * x / 128.0);

                                var newX = x + xo;
                                var newY = y + yo;

                                if (newX > 0 && newX < nWidth)
                                {
                                    pt[x, y].X = (int)newX;
                                }
                                else
                                {
                                    pt[x, y].X = 0;
                                }


                                if (newY > 0 && newY < nHeight)
                                {
                                    pt[x, y].Y = (int)newY;
                                }
                                else
                                {
                                    pt[x, y].Y = 0;
                                }
                            }
                        }

                        var bSrc = (Bitmap)baseMap.Clone();

                        var bitmapData = baseMap.LockBits(new Rectangle(0, 0, baseMap.Width, baseMap.Height),
                            ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
                        var bmSrc = bSrc.LockBits(new Rectangle(0, 0, bSrc.Width, bSrc.Height),
                            ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

                        var scanLine = bitmapData.Stride;

                        var scan0 = bitmapData.Scan0;
                        var srcScan0 = bmSrc.Scan0;

                        unsafe
                        {
                            var p = (byte*)(void*)scan0;
                            var pSrc = (byte*)(void*)srcScan0;

                            var nOffset = bitmapData.Stride - baseMap.Width * 3;

                            for (int y = 0; y < nHeight; ++y)
                            {
                                for (int x = 0; x < nWidth; ++x)
                                {
                                    var xOffset = pt[x, y].X;
                                    var yOffset = pt[x, y].Y;

                                    if (yOffset >= 0 && yOffset < nHeight && xOffset >= 0 && xOffset < nWidth)
                                    {
                                        if (pSrc != null)
                                        {
                                            p[0] = pSrc[yOffset * scanLine + xOffset * 3];
                                            p[1] = pSrc[yOffset * scanLine + xOffset * 3 + 1];
                                            p[2] = pSrc[yOffset * scanLine + xOffset * 3 + 2];
                                        }
                                    }

                                    p += 3;
                                }

                                p += nOffset;
                            }
                        }

                        baseMap.UnlockBits(bitmapData);
                        bSrc.UnlockBits(bmSrc);
                        bSrc.Dispose();
                    }
                }
            }

            else
                return null;
        }

    }
}