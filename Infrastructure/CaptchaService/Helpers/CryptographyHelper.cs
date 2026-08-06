using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace API.Services.CaptchaService.Helpers
{
    public static class CryptographyHelper
    {
        private static readonly byte[] Key = new byte[8] { 35, 170, 47, 22, 77, 2, 230, 160 };
        private static readonly byte[] Iv = new byte[8] { 121, 222, 113, 40, 9, 109, 17, 234 };

        public static string Encrypt(this string text)
        {
            var algorithm = DES.Create();
            var transform = algorithm.CreateEncryptor(Key, Iv);
            var inputBuffer = Encoding.Unicode.GetBytes(text);
            var outputBuffer = transform.TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
            return Convert.ToBase64String(outputBuffer);
        }

        public static string Decrypt(this string text)
        {
            var algorithm = DES.Create();
            var transform = algorithm.CreateDecryptor(Key, Iv);
            var inputBuffer = Convert.FromBase64String(text);
            var outputBuffer = transform.TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
            return Encoding.Unicode.GetString(outputBuffer);
        }
    }
}
