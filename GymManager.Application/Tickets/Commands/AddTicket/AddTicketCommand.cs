using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Application.Tickets.Commands.AddTicket
{
    public class AddTicketCommand : IRequest
    {
        public string Name { get; set; }
    }
}
