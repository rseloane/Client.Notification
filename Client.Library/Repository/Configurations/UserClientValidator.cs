using Client.Library.Entities;
using Client.Library.Repository.Contracts;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Client.Library.Repository.Configurations
{
    public class UserClientValidator : AbstractValidator<Users>
        {
            public UserClientValidator(IClientRepository customerRepository)
            {
                RuleFor(c => c.ClientName).MustAsync(async (clientName, _) =>
                {
                    return await customerRepository.IsEmailUniqueAsync(clientName);
                }).WithMessage("The email must be unique")
                .NotNull().WithMessage("clientName is required.");

                RuleFor(c => c.location).NotNull().WithMessage("Location is required");
                RuleFor(c => c.RegisteredOn).NotNull().WithMessage("registered date is required");

            }
        }
}
