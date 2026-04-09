using Application.DTOS.Requests;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Validators
{
    public class CreateBookingValidator : AbstractValidator<CreateBookingRequestDto>
    {
        public CreateBookingValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required")
                .MaximumLength(50)
                .Matches(@"^[a-zA-Z\s-']+$").WithMessage("First name contains invalid characters");

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required")
                .MaximumLength(50)
                .Matches(@"^[a-zA-Z\s-']+$").WithMessage("Last name contains invalid characters");

            RuleFor(x => x.Telephone)
                .NotEmpty().WithMessage("Telephone is required")
                .MaximumLength(20)
                .Matches(@"^[0-9+\-\s()]+$").WithMessage("Invalid telephone format");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required")
                .EmailAddress().WithMessage("Invalid email format")
                .MaximumLength(100);

            RuleFor(x => x.SmallSuitcases)
                .GreaterThanOrEqualTo(0).WithMessage("Small suitcases cannot be negative")
                .LessThanOrEqualTo(10).WithMessage("Maximum 10 small suitcases allowed");

            RuleFor(x => x.LargeSuitcases)
                .GreaterThanOrEqualTo(0).WithMessage("Large suitcases cannot be negative")
                .LessThanOrEqualTo(5).WithMessage("Maximum 5 large suitcases allowed");

            RuleFor(x => x.AdditionalInformation)
                .MaximumLength(200).WithMessage("Additional information cannot exceed 200 characters");
        }
    }

}
