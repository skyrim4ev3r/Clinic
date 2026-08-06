using Application.ControllersLogic.Publics.Auths.DTOs;
using Application.Core;
using Application.Interfaces.ITokenServices;
using Application.Interfaces.IVerifyPhoneNumberServices;
using Application.Interfaces.IVerifyPhoneNumberServices.Models;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.ControllersLogic.Publics.Auths
{
    public class ForgotPasswordSendCode
    {
        public class Command : IRequest<Result<PhoneNumberSendCodeResultDto>>
        {
            public ForgotPasswordSendCodeInputDto Dto { get; set; }
        }
        public class Handler : IRequestHandler<Command, Result<PhoneNumberSendCodeResultDto>>
        {
            private readonly UserManager<AppUser> _userManager;
            private readonly DataContext _context;
            private readonly IPhoneNumberService _phoneNumberService;

            public Handler(UserManager<AppUser> userManager, DataContext context,
                IPhoneNumberService phoneNumberService)
            {
                _userManager = userManager;
                _context = context;
                _phoneNumberService = phoneNumberService;
            }

            public async Task<Result<PhoneNumberSendCodeResultDto>> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.PhoneNumber == request.Dto.PhoneNumber);
                if(user == null)
                    return Result<PhoneNumberSendCodeResultDto>.Failure(-400, "کاربری با این شماره تلفن یافت نشد");
                var res = await _phoneNumberService.SendCode(user.Id, user.PhoneNumber);
                if (res.ResultCode == CodesConst.VerifyPhoneNumber)
                    res.ResultCode = 200;
                return res;
            }
        }
    }
}
