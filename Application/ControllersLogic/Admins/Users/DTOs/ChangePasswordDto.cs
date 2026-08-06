using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.ControllersLogic.Admins.Users.DTOs
{
    public class ChangePasswordDto
    {
        public string UserId { get; set; }
        public string NewPassword { get; set; }
    }

    public class ChangePasswordDtoValidator : AbstractValidator<ChangePasswordDto>
    {
        public ChangePasswordDtoValidator()
        {
            RuleFor(e => e.NewPassword)
                .NotEmpty().WithMessage("رمز عبور جدید نمیتواند خالی باشد");
        }
    }
}
