
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Commands
{
    /// <summary>
    /// Polecenie dodania nowego zgłoszenia.
    /// </summary>
    public class AddTicketCommand
    {
        public Ticket Ticket { get; }

        public AddTicketCommand(Ticket ticket)
        {
            Ticket = ticket;
        }
    }
}
