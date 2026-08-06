using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Users.DTOs
{
    public class EditUserInfoDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
    }
    public class EditUserInfoDtoValidator : AbstractValidator<EditUserInfoDto>
    {
        public EditUserInfoDtoValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().WithMessage("نام نمیتواند خالی باشد");
            RuleFor(x => x.LastName).NotEmpty().WithMessage("نام خانوادگی نمیتواند خالی باشد");
        }
    }
}
