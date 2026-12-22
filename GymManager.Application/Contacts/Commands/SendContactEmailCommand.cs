using MediatR;
using System.ComponentModel.DataAnnotations;
namespace GymManager.Application.Contacts.Commands;

public class SendContactEmailCommand : IRequest
{
    [Required(ErrorMessage = "Pole Imie i Nazwiko jest wymagane")]
    public string Name { get; set; }

    [Required(ErrorMessage = "Pole Email jest wymangae")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Pole tytuł trzeba uzupełnić")]
    public string Title { get; set; }

    [Required(ErrorMessage = "Wiadomość nie może być pusta")]
    public string Message { get; set; }
    public string AntySpamResult { get; set; }
}
