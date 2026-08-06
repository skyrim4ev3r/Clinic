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
    public class ResetPassword
    {
        public class Command : IRequest<Result<TokenResult>>
        {
            public ResetPasswordDto Dto { get; set; }
        }
        public class Handler : IRequestHandler<Command, Result<TokenResult>>
        {
            private readonly UserManager<AppUser> _userManager;
            private readonly DataContext _context;
            private readonly ITokenService _tokenService;
            private readonly IPhoneNumberService _phoneNumberService;

            public Handler(UserManager<AppUser> userManager, DataContext context, ITokenService tokenService,
                IPhoneNumberService phoneNumberService)
            {
                _userManager = userManager;
                _context = context;
                _tokenService = tokenService;
                _phoneNumberService = phoneNumberService;
            }

            public async Task<Result<TokenResult>> Handle(Command request, CancellationToken cancellationToken)
            {
                var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName.Equals(request.Dto.UserName.ToUpper()));
                if (user == null)
                {
                    return Result<TokenResult>.Failure(-400, "کاربری با مشخصات وارد شده در سامانه یافت نشد");
                }

                var identityResult =
                    await _userManager.ResetPasswordAsync(user, request.Dto.ResetToken, request.Dto.NewPassword);

                if (!identityResult.Succeeded)
                {
                    var errorMessage = identityResult.Errors.First().Description;
                    return Result<TokenResult>.Failure(-400, errorMessage);
                }

                return Result<TokenResult>.Success(200, "رمز عبور با موفقیت تغییر یافت", await _tokenService.CreateTokenResult(user));
                
            }
        }
    }
}
