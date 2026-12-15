using FluentValidation;
using SparePackaging.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace SparePackaging.Application.Helpers.Validators
{
    public class RegisterDtoValidator:AbstractValidator<RegisterDto>   
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.VendorId).NotNull().GreaterThan(0);
            RuleFor(x => x.UserName).NotEmpty();
            RuleFor(x => x.Password).NotEmpty().Length(4, 32);
            RuleFor(x => x.ConfirmedPassword).Equal(x => x.Password);
            RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(128);
            RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^\d{10}$");

            RuleFor(x => x.Name).NotEmpty().MaximumLength(128);

            RuleFor(x => x.ProfileImage).MaximumLength(64);


        }
    }
}
