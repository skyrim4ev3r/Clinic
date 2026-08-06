using Application.ControllersLogic.Publics.Auths.DTOs;
using Application.Core;
using Application.Interfaces.ITokenServices;
using Application.Interfaces.IVerifyPhoneNumberServices;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Persistence;

namespace Application.ControllersLogic.Publics.Auths
{
    public class Login
    {
        public class Query : IRequest<Result<object>>
        {
            public LoginDto Dto { get; set; }
        }
        public class Handler : IRequestHandler<Query, Result<object>>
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

            public async Task<Result<object>> Handle(Query request, CancellationToken cancellationToken)
            {
                var user = await _userManager.FindByNameAsync(request.Dto.UserName);
                if (user == null)
                    return Result<object>.Failure(-400, "نام کاربری یا رمز عبور اشتباه میباشد");

                var signInResult = await _userManager.CheckPasswordAsync(user, request.Dto.Password);
                if (!signInResult)
                    return Result<object>.Failure(-400, "نام کاربری یا رمز عبور اشتباه میباشد");

                if (user.IsDeleted)
                {
                    return Result<object>.Failure(-400, $"نام کاربری {request.Dto.UserName} غیر فعال شده است جهت فعال سازی با پشتیبانی تماس بگیرید");
                }
                if(user.PhoneNumberConfirmed == false)
                {
                    var res = await _phoneNumberService.SendCode(user.Id, user.PhoneNumber);
                    return Result<object>.Success(CodesConst.VerifyPhoneNumber, res.ResultMessage, res.Value); ;
                }
                var tokenResult = await _tokenService.CreateTokenResult(user);
                return Result<object>.Success(200, "با موفقیت وارد حساب کاربری خود شدید", tokenResult);

            }
        }
    }
}
