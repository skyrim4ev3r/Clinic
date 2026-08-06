using API.ActionFilters;
using Application.ControllersLogic.Admins.Users.DTOs;
using Application.Core;
using Application.Core.AppPagedList;
using Application.Interfaces.ITokenServices;
using AutoMapper;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Admins
{
    [ControllerName("Admins: User")]
    [Route("Admins/[controller]")]
    [AdminCanManageCustomers]
    [Authorize(Roles = Roles.Admin)]
    public class UserController : BaseApiController
    {
        private readonly DataContext _context;
        private readonly ILogger<UserController> _logger;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;

        public UserController(DataContext context, ILogger<UserController> logger, IMapper mapper, UserManager<AppUser> userManager, ITokenService tokenService)
        {
            _context = context;
            _logger = logger;
            _mapper = mapper;
            _userManager = userManager;
            _tokenService = tokenService;
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> List(ListDto dto)
        {
            
            var query = _context.Users.Where(x => x.Role != SingleRole.SuperAdmin)
                .AsQueryable();

            if (dto.Role != null)
                query = query.Where(x => x.Role == dto.Role);

            if(dto.Filter != null)
            {
                var items = dto.Filter.Split(' ');
                foreach(var item in items)
                {
                    query = query.Where(x => x.NationalNumber.Contains(item)
                    || x.UserName.Contains(item)
                    || x.FirstName.Contains(item)
                    || x.LastName.Contains(item)
                    || x.PhoneNumber.Contains(item));
                }
            }

            var res = await query.Select(x => 
            new AppUserDto
            {
                CreatedAt = x.CreatedAt,
                FirstName = x.FirstName,
                LastName = x.LastName,
                IsDeleted = x.IsDeleted,
                NationalNumber = x.NationalNumber,
                PhoneNumber = x.PhoneNumber,
                UserId = x.Id,
                Email = x.Email,
                PhoneNumberConfirmed = x.PhoneNumberConfirmed,
                Role = x.Role
                //TotalAppointment = x.UserPhysicianProfileClanedars.Where(x => x.IsDeleted == false).Count()
            }

            ).OrderBy(x => x.CreatedAt).CreatePagedListAsync(dto);
            return Ok(Result<PagedList<AppUserDto>>.Success(200, "عملیات با موفقیت انجام شد", res));
        }


        [HttpPut("[action]/{userId}")]
        public async Task<IActionResult> SoftDelete(string userId)
        {
            var result = await _context.Users.FirstOrDefaultAsync(x => x.Id.Equals(userId));
            if (result == null)
                return HandleResult(Result<string>.Failure(-400, "کاربر پیدا نشد"));
            result.IsDeleted = !result.IsDeleted;
            _context.Users.Update(result);
            await _context.SaveChangesAsync();
            return HandleResult(Result<string>.Success(200, "عملیات با موفقیت انجام شد"));
        }

        [HttpPut("[action]/{pnOld}/{pnNew}")]
        public async Task<IActionResult> ChangePhoneNumber(string pnOld, string pnNew)
        {
            if (await _context.Users.AnyAsync(x => x.PhoneNumber == pnNew))
                return BadRequest(Result<string>.Failure(-400,"شماره تلفن جدید قبلا ثبت نام کرده است"));

            var user = await _userManager.Users.SingleOrDefaultAsync(x => x.NationalNumber == pnOld);
            if (user == null)
                return BadRequest(Result<string>.Failure(-400, "کاربر پیدا نشد"));

            user.PhoneNumber = pnNew;
            await _userManager.UpdateAsync(user);
            return HandleResult(Result<string>.Success(200, "عملیات با موفقیت انجام شد"));
        }

        [HttpPut("[action]/{userId}")]
        public async Task<IActionResult> ConfirmPhoneNumber(string userId)
        {
            var result = await _context.Users.FirstOrDefaultAsync(x => x.Id.Equals(userId));
            if (result == null)
                return HandleResult(Result<string>.Failure(-400, "کاربر پیدا نشد"));
            result.PhoneNumberConfirmed = !result.PhoneNumberConfirmed;
            _context.Users.Update(result);
            await _context.SaveChangesAsync();
            return HandleResult(Result<string>.Success(200, "عملیات با موفقیت انجام شد"));
        }

        [HttpPut("[action]")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var result = await _context.Users.FirstOrDefaultAsync(x => x.Id.Equals(dto.UserId));
            if (result == null)
                return HandleResult(Result<string>.Failure(-400, "کاربر پیدا نشد"));

            await _userManager.RemovePasswordAsync(result);
            await _userManager.AddPasswordAsync(result, dto.NewPassword);

            return HandleResult(Result<string>.Success(200, "عملیات با موفقیت انجام شد"));
        }

        [HttpGet("[action]/{userId}")]
        public async Task<IActionResult> GetToken(string userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
                return BadRequest(Result<string>.Failure(-400, "کاربر پیدا نشد"));
            var x = await _tokenService.CreateTokenResult(user);
            return HandleResult(Result<string>.Success(200, "عملیات با موفقیت انجام شد", x.AccessToken));
        }

        [HttpPatch("[action]/{userId}")]
        [AdminCanManageAdmins]
        public async Task<IActionResult> ChangeRole(string userId)
        {
            var user =await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
                return BadRequest(Result<string>.Failure(-400, "کاربر پیدا نشد"));
            if(user.Role == SingleRole.User)
                user.Role = SingleRole.Admin;
            else if(user.Role == SingleRole.Admin)
                user.Role = SingleRole.User;
            await _userManager.UpdateAsync(user);
            return HandleResult(Result<string>.Success(200, "عملیات با موفقیت انجام شد"));
        }
    }
}
