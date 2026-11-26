
using System;

namespace MiniHelpDesk.Commands
{
    /// <summary>
    /// Polecenie usunięcia zgłoszenia.
    /// </summary>
    public class DeleteTicketCommand
    {
        public Guid TicketId { get; }

        public DeleteTicketCommand(Guid ticketId)
        {
            TicketId = ticketId;
        }
    }
}
