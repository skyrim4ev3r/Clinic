using Application.Core;
using Application.Interfaces.IAppRandomHelpers;
using Application.Interfaces.ITokenServices;
using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Persistence;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Infrastructure.TokenServices
{
    public class TokenService : ITokenService
    {
        private readonly TokenServiceSettings _settings;
        private readonly IAppRandomHelper _appRandomHelper;
        private readonly DataContext _context;

        public TokenService(TokenServiceSettings settings,
            IAppRandomHelper appRandomHelper,
            DataContext context)
        {
            _settings = settings;
            _appRandomHelper = appRandomHelper;
            _context = context;
        }

        public async Task<TokenResult> CreateTokenResult(AppUser user)
        {
            var accessToken = await CreateAccessToken(user);
            var refreshToken = await CreateRefreshToken(user);
            return new TokenResult
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        private async Task<string> CreateAccessToken(AppUser user)
        {
            string role = Roles.User;
            if(user.Role == SingleRole.Admin || user.Role == SingleRole.SuperAdmin)
            {
                role = Roles.Admin;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("userName", user.UserName),
                new Claim(ClaimTypes.Role, role),
            };

            if (role == Roles.Admin) 
            { 
                if(user.Role == SingleRole.SuperAdmin)
                {
                    claims.Add(new Claim("AAL", "1111111"));
                }
                else
                {
                    string aal = "";
                    var aalDb = await _context.AdminAccessLevels.FirstOrDefaultAsync(x => x.UserId == user.Id);
                    if(aalDb != null)
                    {
                        aal += aalDb.CanManageAdmins ? "1" : "0";
                        aal += aalDb.CanManageCustomers ? "1" : "0";
                        aal += aalDb.CanManageAppointments ? "1" : "0";
                        aal += aalDb.CanManageServices ? "1" : "0";
                        aal += aalDb.CanAccessReports ? "1" : "0";
                        aal += aalDb.CanManageAppointmentSettings ? "1" : "0";
                        aal += aalDb.CanAccessAccounting ? "1" : "0";
                    }
                    else
                    {
                        aal = "0000000";
                    }
                    claims.Add(new Claim("AAL", aal));
                }
            }


            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddMinutes(_settings.AccessTokenExpirationInMinutes),
                SigningCredentials = creds,
                Audience = _settings.Issuer,
                Issuer = _settings.Issuer,
            };
            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
        private async Task<string> CreateRefreshToken(AppUser user)
        {
            var refreshToken = _appRandomHelper.GetRandomString(45);
            refreshToken += Guid.NewGuid().ToString();

            _context.AppRefreshTokens.Add(new AppRefreshToken
            {
                Id = Guid.NewGuid().ToString(),
                CreatedAt = DateTime.Now,
                IsInvoked = false,
                RefreshToken = refreshToken,
                UserId = user.Id,
                ExpireAt = DateTime.Now.AddHours(_settings.RefreshTokenExpirationInHours),
            });
            await _context.SaveChangesAsync();

            return refreshToken;
        }
    }
}
