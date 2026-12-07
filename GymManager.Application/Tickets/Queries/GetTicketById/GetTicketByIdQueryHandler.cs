using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManager.Application.Tickets.Queries.GetTicketById
{
    public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketDto>
    {
        public async Task<TicketDto> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
        {
            var id = request.Id;
            // pobieramy dane z bazy danych 
            // dao

            return new TicketDto
            {
                Id = request.Id,
                Name = "Domyślna nazwa zaślepki"
            };
        }
    }
}
