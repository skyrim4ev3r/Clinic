using Application.Core;
using Application.Interfaces.IVerifyPhoneNumberServices.Models;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IVerifyPhoneNumberServices
{
    public interface IPhoneNumberService
    {
        public Task<Result<PhoneNumberSendCodeResultDto>> SendCode(string userId, string phoneNumber);
        public Task<Result<PhoneNumberVerifyCodeResultDto>> VerifyCode(string Id, string Code);
    }
}
