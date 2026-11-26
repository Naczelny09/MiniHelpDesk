
using System.Collections.Generic;
using System.Linq;
using MiniHelpDesk.Models;
using MiniHelpDesk.Services;

namespace MiniHelpDesk.Queries
{
    /// <summary>
    /// Obsługuje zapytanie o wszystkie zgłoszenia.
    /// </summary>
    public class GetAllTicketsHandler
    {
        private readonly TicketRepository _repository;

        public GetAllTicketsHandler(TicketRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<Ticket> Handle(GetAllTicketsQuery query)
        {
            return _repository.Tickets.ToList();
        }
    }
}
