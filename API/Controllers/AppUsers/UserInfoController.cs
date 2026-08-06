using Application.ControllersLogic.Users.DTOs;
using Application.Core;
using Application.Interfaces.IAccessors;
using Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers.Users
{
    [ApiVersion("1.0")]
    [ControllerName("Users: UserInfo")]
    [Route("Users/[controller]")]
    [Authorize]
    public class UserInfoController : BaseApiController
    {
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<AppUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly DataContext _context;
        private readonly IUserAccessor _userAccessor;

        public UserInfoController(IWebHostEnvironment environment,
            UserManager<AppUser> userManager, IHttpContextAccessor httpContextAccessor,
            DataContext context, IUserAccessor userAccessor)
        {
            _environment = environment;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _context = context;
            _userAccessor = userAccessor;
        }

        [HttpGet]
        public async Task<IActionResult> GetUserInfo()
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id.Equals(_userAccessor.GetUserId()));

            var result = new GetUserInfoDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                NationalNumber = user.NationalNumber,
                Id = user.Id,
            };

            //if (user.ProfilePhotoFilePath != null && user.ProfilePhotoFileName != null)
            //{
            //    var impath = Path.Combine(_environment.ContentRootPath, "uploads", "users", "profiles");
            //    var path = Path.Combine(impath, user.ProfilePhotoFileName);

            //    if (System.IO.File.Exists(path))
            //    {
            //        var imageArray = await System.IO.File.ReadAllBytesAsync(path);
            //        result.ProfilePhotoBase64 = Convert.ToBase64String(imageArray);
            //    }
            //}

            return Ok(Result<GetUserInfoDto>.Success(200, "اطلاعات با موفقیت بارگذاری شد", result));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUserInfo(EditUserInfoDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id.Equals(_userAccessor.GetUserId()));

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Email = dto.Email;
            user.NormalizedEmail = dto.Email?.ToUpper();

            var identityResult = await _userManager.UpdateAsync(user);
            if (identityResult.Succeeded)
            {
                return HandleResult(Result<string>.Success(200, "اطلاعات حساب کاربری با موفقیت ویرایش شد"));
            }

            return HandleResult(Result<string>.Failure(-400, identityResult.Errors.First().Description));
        }

        //[HttpPut("[action]")]
        //public async Task<IActionResult> ProfilePhoto([FromForm] UpdateUserProfilePhotoDto dto)
        //{
        //    var user = _myUserService.GetUser();

        //    string path = null;
        //    string fileName = null;
        //    string base64 = null;

        //    if (dto?.ProfilePhotoFile?.Length > 0)
        //    {
        //        var extension = Path.GetExtension(dto.ProfilePhotoFile.FileName);
        //        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

        //        if (!allowedExtensions.Contains(extension))
        //        {
        //            return CommandResultV3(ResultV3<string>.FailureV3(400, "فرمت تصویر پروفایل مجاز نمی باشد"));
        //        }

        //        path = Path.Combine(_environment.ContentRootPath, "uploads", "users", "profiles");
        //        fileName = Guid.NewGuid() + extension;
        //        var filePath = Path.Combine(path, fileName);

        //        if (!Directory.Exists(path))
        //        {
        //            Directory.CreateDirectory(path);
        //        }

        //        await using var fileStream = new FileStream(filePath, FileMode.Create);
        //        var readStream = dto.ProfilePhotoFile.OpenReadStream();

        //        Image.FromStream(readStream)
        //            .ResizeImage(850)
        //            .SetResolution(72, 72)
        //            .Save(fileStream, ImageFormat.Jpeg);

        //        await fileStream.DisposeAsync();

        //        var imageArray = await System.IO.File.ReadAllBytesAsync(filePath);
        //        base64 = Convert.ToBase64String(imageArray);
        //    }

        //    var command = new UpdateUserProfilePhoto.Command(user.Id, path, fileName);
        //    var commandResult = await Mediator.Send(command);

        //    if (!commandResult.IsSucceeded)
        //    {
        //        return CommandResultV3(ResultV3<string>.FailureV3(-400, commandResult.Exception.Message));
        //    }

        //    var result = new UpdateUserProfilePhotoResultDto(base64);
        //    return HandleResultV3(ResultV3<UpdateUserProfilePhotoResultDto>.SuccessV3(200, "عملیات با موفقیت انجام شد", result));
        //}

        [HttpPut("[action]")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(x => x.Id.Equals(_userAccessor.GetUserId()));

            var identityResult =
                await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);

            if (!identityResult.Succeeded)
            {
                var errorMessage = identityResult.Errors.First().Description;
                return HandleResult(Result<string>.Failure(-400, errorMessage));
            }

            return HandleResult(Result<string>.Success(200, "رمز عبور با موفقیت تغییر کرد"));
        }
    }
}