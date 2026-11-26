
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Commands
{
    /// <summary>
    /// Polecenie aktualizacji zgłoszenia.
    /// </summary>
    public class UpdateTicketCommand
    {
        public Ticket Ticket { get; }

        public UpdateTicketCommand(Ticket ticket)
        {
            Ticket = ticket;
        }
    }
}
