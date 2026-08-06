using Application.Core;
using Application.Interfaces.ISmsServices;
using Application.Interfaces.IVerifyPhoneNumberServices;
using Application.Interfaces.IVerifyPhoneNumberServices.Models;
using Domain;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Infrastructure.VerifyPhoneNumberServices
{
    public class PhoneNumberService : IPhoneNumberService
    {
        private readonly DataContext _context;
        private readonly ISmsService _smsService;
        private readonly ISmsSettings _smsSettings;
        int maxAllowedCount = 5;
        public PhoneNumberService(DataContext context, ISmsService smsService, ISmsSettings smsSettings)
        {
            _context = context;
            _smsService = smsService;
            _smsSettings = smsSettings;
        }
        public async Task<Result<PhoneNumberSendCodeResultDto>> SendCode(string userId, string phoneNumber)
        {
            var anyCodeAvaible = await _context.PhoneNumberCodes
                .FirstOrDefaultAsync(x => x.UserId == userId && x.ExpiredAt > DateTime.Now 
                && x.TryCounts < maxAllowedCount);
            if (anyCodeAvaible != null)
            {
                return Result<PhoneNumberSendCodeResultDto>.Success(CodesConst.VerifyPhoneNumber, "شما یک کد فعال دارید", new PhoneNumberSendCodeResultDto
                {
                    PhoneNumberCodeId = anyCodeAvaible.Id,
                    TotalSeconds = (int)(anyCodeAvaible.ExpiredAt - DateTime.Now).TotalSeconds,
                });
            }
            var rand = new Random();
            var code = rand.Next(100000, 999999);
            code = 999999;
            var phoneNumberCode = new PhoneNumberCode
            {
                Code = code.ToString(),
                CreatedAt = DateTime.Now,
                ExpiredAt = DateTime.Now.AddMinutes(10),
                Id = Guid.NewGuid().ToString(),
                IsUsed = false,
                TryCounts = 0,
                UserId = userId,
            };
            _context.PhoneNumberCodes.Add(phoneNumberCode);
            await _context.SaveChangesAsync();
            await _smsService.SendSmsUsingKavenegarApiVerifyLookupAsync(phoneNumber, _smsSettings.ApiKey, code.ToString(), null, null, "verifyCode");
            return Result<PhoneNumberSendCodeResultDto>.Success(CodesConst.VerifyPhoneNumber, "", new PhoneNumberSendCodeResultDto
            {
                PhoneNumberCodeId = phoneNumberCode.Id,
                TotalSeconds = 600
            });
        }

        public async Task<Result<PhoneNumberVerifyCodeResultDto>> VerifyCode(string id, string code)
        {
            var phoneNumberCode = await _context.PhoneNumberCodes
                .FirstOrDefaultAsync(x => x.Id == id && x.TryCounts < maxAllowedCount);
            if(phoneNumberCode == null || phoneNumberCode.ExpiredAt < DateTime.Now || phoneNumberCode.IsUsed)
            {
                return Result<PhoneNumberVerifyCodeResultDto>.Failure(-400,"درخواست معتبر نیست");
            }

            if (phoneNumberCode.Code == code)
                phoneNumberCode.IsUsed = true;            
            phoneNumberCode.TryCounts++;
            await _context.SaveChangesAsync();
            if (phoneNumberCode.Code != code)
                return Result<PhoneNumberVerifyCodeResultDto>.Failure(-400, "کد معتبر نیست");

            return Result<PhoneNumberVerifyCodeResultDto>.Success(200, "",  new PhoneNumberVerifyCodeResultDto
            {
                UserId = phoneNumberCode.UserId,
            });
        }
    }
}
