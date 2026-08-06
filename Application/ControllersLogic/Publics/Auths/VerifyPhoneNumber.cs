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
    public class VerifyPhoneNumber
    {
        public class Command : IRequest<Result<TokenResult>>
        {
            public VerifyPhoneNumberDto Dto { get; set; }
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
                var res = await _phoneNumberService.VerifyCode(request.Dto.PhoneNumberCodeId, request.Dto.Code);
                if(res.ResultCode == 200)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == res.Value.UserId);
                    user.PhoneNumberConfirmed = true;
                    await _context.SaveChangesAsync();
                    return Result<TokenResult>.Success(200, "", await _tokenService.CreateTokenResult(user));
                }
                return Result<TokenResult>.Failure(res.ResultCode, res.ResultMessage);

            }
        }
    }
}
