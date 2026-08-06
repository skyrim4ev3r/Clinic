using Application.Core;
using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Extensions.IHostExtensions
{
    public static class AutoCreateRolesExtension
    {
        public static IHost AutoCreateRoles(this IHost host)
        {
            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                    var userManager = services.GetRequiredService<UserManager<AppUser>>();
                    if (!roleManager.RoleExistsAsync(Roles.User).Result)
                    {
                        roleManager.CreateAsync(new IdentityRole(Roles.User)).Wait();
                    }

                    if (!userManager.Users.AnyAsync(x => x.UserName.ToUpper() == "admin".ToUpper()).Result)
                    {
                        userManager.CreateAsync(new AppUser
                        {
                            UserName = "admin",
                            CreatedAt = DateTime.UtcNow,
                            IsDeleted = false,
                            Role = SingleRole.SuperAdmin,
                        }, "123123123").Wait();
                    }
                    //if (!roleManager.RoleExistsAsync(MicroServiceRoles.Physician).Result)
                    //{
                    //    roleManager.CreateAsync(new IdentityRole(MicroServiceRoles.Physician)).Wait();
                    //}
                }
                catch (Exception e)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(e, "Error During Creating Roles");
                }
            }
            return host;
        }
    }
}
