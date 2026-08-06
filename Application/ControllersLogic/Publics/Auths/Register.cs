using Application.ControllersLogic.Publics.Auths.DTOs;
using Application.Core;
using Application.Interfaces.IVerifyPhoneNumberServices;
using Application.Interfaces.IVerifyPhoneNumberServices.Models;
using Domain;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace Application.ControllersLogic.Publics.Auths
{
    public class Register
    {
        public class Command : IRequest<Result<PhoneNumberSendCodeResultDto>>
        {
            public RegisterDto Dto { get; set; }
        }
        public class Handler : IRequestHandler<Command, Result<PhoneNumberSendCodeResultDto>>
        {
            private readonly UserManager<AppUser> _userManager;
            private readonly DataContext _context;
            private readonly IPhoneNumberService _phoneNumberService;

            public Handler(UserManager<AppUser> userManager, DataContext context, IPhoneNumberService phoneNumberService)
            {
                _userManager = userManager;
                _context = context;
                _phoneNumberService = phoneNumberService;
            }

            public async Task<Result<PhoneNumberSendCodeResultDto>> Handle(Command request, CancellationToken cancellationToken)
            {
                if (await _context.Users.AnyAsync(x => x.UserName.ToUpper() == request.Dto.NationalNumber.ToUpper()))
                    return Result<PhoneNumberSendCodeResultDto>.Failure(-400, "این کد ملی در سامانه ثبت شده است");
                
                if (await _context.Users.AnyAsync(x => x.PhoneNumber == request.Dto.PhoneNumber))
                    return Result<PhoneNumberSendCodeResultDto>.Failure(-400, "این شماره تلفن در سامانه ثبت شده است");
                var user = new AppUser
                {
                    PhoneNumber = request.Dto.PhoneNumber,
                    UserName = request.Dto.NationalNumber,
                    NationalNumber = request.Dto.NationalNumber,
                    IsDeleted = false,
                    CreatedAt = DateTime.Now,
                    FirstName = request.Dto.FirstName,
                    LastName = request.Dto.LastName,
                    Role = SingleRole.User,
                    PhoneNumberConfirmed = false
                };

                var identityResult = await _userManager.CreateAsync(user, request.Dto.Password);
                if (!identityResult.Succeeded)
                {
                    return Result<PhoneNumberSendCodeResultDto>.Failure(-400, identityResult.Errors.First().Description);
                }

                return await _phoneNumberService.SendCode(user.Id, user.PhoneNumber);
            }
        }
    }
}
