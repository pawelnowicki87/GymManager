using GymManager.Application.Common.Interfaces;
using GymManager.Application.Dictionaries;
using MediatR;

namespace GymManager.Application.Contacts.Commands;

public class SendContactEmailCommandHandler : IRequestHandler<SendContactEmailCommand>
{
    private readonly IEmail _email;
    private readonly IAppSettingsService _appSettings;
    
    public SendContactEmailCommandHandler(IEmail email, IAppSettingsService appSettings)
        {
        _email = email;
        _appSettings = appSettings;
    }

    public async Task<Unit> Handle(SendContactEmailCommand request, CancellationToken cancellationToken)
    {
        var body = $"Nazwa: {request.Name}. <br /> E-mail nadawcy: {request.Email}.<br /> Tytuł wiadomości {request.Title}. <br /> Wiadomość: {request.Message}.<br /> Wysłano z GymManager.";

        await _email.SendAsync($"Wiadomośćz GymManager: {request.Title}", body, await _appSettings.Get(SettingsDict.AdminEmail));

        return Unit.Value;
    }
}
