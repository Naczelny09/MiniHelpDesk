
using System;
using MiniHelpDesk.Services;

namespace MiniHelpDesk.Commands
{
    /*
     * Klasa obsługuje polecenie dodania nowego zgłoszenia.
     * Odpowiada za walidację danych i przekazanie
     * poprawnego zgłoszenia do repozytorium.
     */
    public class AddTicketHandler
    {
        private readonly TicketRepository _repository;

        /*
         * Konstruktor otrzymuje repozytorium,
         * w którym będą przechowywane zgłoszenia.
         */
        public AddTicketHandler(TicketRepository repository)
        {
            _repository = repository;
        }

        /*
         * Metoda obsługuje polecenie dodania zgłoszenia.
         * Najpierw sprawdza poprawność danych,
         * a następnie zapisuje zgłoszenie w repozytorium.
         */
        public void Handle(AddTicketCommand command)
        {
            var errors = TicketValidator.Validate(command.Ticket);

            if (errors.Count > 0)
                throw new ArgumentException(string.Join("\n", errors));

            _repository.Add(command.Ticket);
        }
    }
}
