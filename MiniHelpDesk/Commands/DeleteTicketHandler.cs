
using System;
using MiniHelpDesk.Services;

namespace MiniHelpDesk.Commands
{
    /*
     * Klasa obsługuje polecenie usunięcia zgłoszenia.
     * Współpracuje z repozytorium, aby usunąć
     * zgłoszenie o wskazanym identyfikatorze.
     */
    public class DeleteTicketHandler
    {
        private readonly TicketRepository _repository;

        /*
         * Konstruktor przyjmuje repozytorium,
         * z którego będą usuwane zgłoszenia.
         */
        public DeleteTicketHandler(TicketRepository repository)
        {
            _repository = repository;
        }

        /*
         * Metoda wykonuje polecenie usunięcia zgłoszenia.
         * Jeśli zgłoszenie nie istnieje, zgłasza wyjątek.
         */
        public void Handle(DeleteTicketCommand command)
        {
            bool removed = _repository.Remove(command.TicketId);

            if (!removed)
                throw new InvalidOperationException(
                    "Nie znaleziono zgłoszenia do usunięcia.");
        }
    }
}
