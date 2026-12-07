using MediatR;
using Microsoft.Extensions.Logging;


namespace GymManager.Application.Tickets.Commands.AddTicket
{
    public class AddTicketCommandHandler : IRequestHandler<AddTicketCommand>
    {
        private readonly ILogger _logger;

        public AddTicketCommandHandler(ILogger<AddTicketCommandHandler> logger)
        {
            _logger = logger;
        }
        public async Task<Unit> Handle(AddTicketCommand request, CancellationToken cancellationToken)
        {
            //    var ticket = new Tickets();

            //    ticket.Name = request.Name;

            _logger.LogInformation("nie ma co tamto");

            return Unit.Value;
        }
    }
}
