using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.Calendars.DTOs
{
    public class CreateDto
    {
        public int Year { get; set; }
        public IList<CreateCalendarDto> Calendars { get; set; }
    }
    public class CreateDtoValidator : AbstractValidator<CreateDto>
    {
        public CreateDtoValidator()
        {
            RuleFor(x => x.Year).NotNull().NotEmpty().GreaterThan(0).LessThan(3000);
            RuleFor(x => x.Calendars).NotNull().NotEmpty();
        }
    }
    public class CreateCalendarDto
    {
        public int Month { get; set; }
        public int Day { get; set; }
        public bool IsAvaiable { get; set; }
    }
}
