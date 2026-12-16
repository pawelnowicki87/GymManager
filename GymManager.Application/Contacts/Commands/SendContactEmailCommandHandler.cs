using GymManager.Application.Common.Interfaces;
using MediatR;
namespace GymManager.Application.Contacts.Commands;

public class SendContactEmailCommandHandler : IRequestHandler<SendContactEmailCommand>
{
    private readonly IEmail _email;

    public SendContactEmailCommandHandler(IEmail email)
        {
        _email = email;
    }

    public async Task<Unit> Handle(SendContactEmailCommand request, CancellationToken cancellationToken)
    {
        var body = $"Nazwa: {request.Name}. <br /> E-mail nadawcy: {request.Email}.<br /> Tytuł wiadomości {request.Title}. <br /> Wiadomość: {request.Message}.<br /> Wysłano z GymManager.";

        await _email.SendAsync($"Wiadomośćz GymManager: {request.Title}", body, "pawel.nowicki87@o2.pl");

        return Unit.Value;
    }
}
