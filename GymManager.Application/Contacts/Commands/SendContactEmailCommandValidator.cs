using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Application.Contacts.Commands;

public class SendContactEmailCommandValidator : AbstractValidator<SendContactEmailCommand>
{
    //public SendContactEmailCommandValidator()
    //    {
    //    RuleFor(x => x.Name)
    //    .NotEmpty().WithMessage("Pole 'imie i nazwisko' jest wymagae ziom");
    //    }
}
