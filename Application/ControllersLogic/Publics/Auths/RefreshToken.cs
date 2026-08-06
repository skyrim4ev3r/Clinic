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
    public class RefreshToken
    {
        public class Command : IRequest<Result<TokenResult>>
        {
            public RefreshTokenDto Dto { get; set; }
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
                var token = await _context.AppRefreshTokens
                    .Include(x => x.User)
                    .FirstOrDefaultAsync(x => x.RefreshToken == request.Dto.RefreshToken);

                if(token == null || token.ExpireAt < DateTime.Now)
                {
                    return Result<TokenResult>.Failure(-400, "");
                }

                return Result<TokenResult>.Success(200, "رمز عبور با موفقیت تغییر یافت", await _tokenService.CreateTokenResult(token.User));                
            }
        }
    }
}
