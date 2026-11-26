
using System;
using MiniHelpDesk.Services;

namespace MiniHelpDesk.Commands
{
    /// <summary>
    /// Obsługuje aktualizację zgłoszenia.
    /// </summary>
    public class UpdateTicketHandler
    {
        private readonly TicketRepository _repository;

        public UpdateTicketHandler(TicketRepository repository)
        {
            _repository = repository;
        }

        public void Handle(UpdateTicketCommand command)
        {
            var errors = TicketValidator.Validate(command.Ticket);

            if (errors.Count > 0)
                throw new ArgumentException(string.Join("\n", errors));

            _repository.Update(command.Ticket);
        }
    }
}
