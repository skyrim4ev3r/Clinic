using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.ControllersLogic.Admins.DefaultSchedules.DTOs
{
    public class CreateDto
    {
        public int StartMinute { get; set; }
        public int FinishMinute { get; set; }
        public string ClinikServiceId { get; set; }
    }
    public class CreateDtoValidator : AbstractValidator<CreateDto>
    {
        public CreateDtoValidator()
        {
            RuleFor(x => x.ClinikServiceId).NotEmpty();
            RuleFor(x => x.StartMinute)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(1440);
            RuleFor(x => x.FinishMinute)
                .GreaterThanOrEqualTo(0)
                .LessThanOrEqualTo(1440);
        }
    }
}
