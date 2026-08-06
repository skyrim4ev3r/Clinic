using Application.ControllersLogic.Publics.Auths.DTOs;
using Application.Core;
using Application.Interfaces.ITokenServices;
using Application.Interfaces.IVerifyPhoneNumberServices;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.ControllersLogic.Publics.Auths
{
    public class ForgotPasswordVerifyCode
    {
        public class Command : IRequest<Result<ForgotPasswordVerifyCodeResultDto>>
        {
            public ForgotPasswordVerifyCodeDto Dto { get; set; }
        }
        public class Handler : IRequestHandler<Command, Result<ForgotPasswordVerifyCodeResultDto>>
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

            public async Task<Result<ForgotPasswordVerifyCodeResultDto>> Handle(Command request, CancellationToken cancellationToken)
            {
                var res = await _phoneNumberService.VerifyCode(request.Dto.PhoneNumberCodeId, request.Dto.Code);
                if(res.ResultCode == 200)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == res.Value.UserId);
                    if(user.PhoneNumberConfirmed == false)
                    {
                        user.PhoneNumberConfirmed = true;
                        await _context.SaveChangesAsync();
                    }
                    var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);

                    if (string.IsNullOrEmpty(resetToken))
                    {
                        return Result<ForgotPasswordVerifyCodeResultDto>.Failure(-400, "در بازنشانی رمز عبور مشکلی پیش آمده است");
                    }

                    return Result<ForgotPasswordVerifyCodeResultDto>.Success(200, "", new ForgotPasswordVerifyCodeResultDto
                    {
                        ResetToken = resetToken
                    });
                }
                return Result<ForgotPasswordVerifyCodeResultDto>.Failure(res.ResultCode, res.ResultMessage);

            }
        }
    }
}
