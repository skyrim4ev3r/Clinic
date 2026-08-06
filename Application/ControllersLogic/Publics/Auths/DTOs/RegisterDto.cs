using FluentValidation;
using System.ComponentModel.DataAnnotations;

namespace Application.ControllersLogic.Publics.Auths.DTOs
{
    public class RegisterDto
    {
        public string PhoneNumber { get; set; }
        public string Password { get; set; }
        public string NationalNumber { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }

    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("شماره تلفن نمیتواند خالی باشد")
                .Length(11).WithMessage("شماره تلفن نمیتواند خالی باشد");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("رمز عبور نمیتواند خالی باشد")
                .Length(6, 40).WithMessage("رمز عبور باید بین 6 تا 40 کاراکتر باشد");
            RuleFor(x => x.NationalNumber)
                .NotEmpty().WithMessage("کد ملی نمیتواند خالی باشد");
        }
    }
}
