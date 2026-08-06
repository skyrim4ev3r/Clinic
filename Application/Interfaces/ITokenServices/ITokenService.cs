using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.ITokenServices
{
    public interface ITokenService
    {
        Task<TokenResult> CreateTokenResult(AppUser user);
    }
}
