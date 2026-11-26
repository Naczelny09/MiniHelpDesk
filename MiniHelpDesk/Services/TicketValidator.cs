using System;
using System.Collections.Generic;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Services
{
    /*
     * Klasa odpowiada za sprawdzanie poprawności danych zgłoszenia.
     * Kontroluje nazwę, opis oraz wybrany priorytet.
     */
    public static class TicketValidator
    {
        /*
         * Sprawdza poprawność wszystkich wymaganych pól zgłoszenia.
         * Zwraca listę błędów. Pusta lista oznacza poprawne dane.
         */
        public static List<string> Validate(Ticket ticket)
        {
            ArgumentNullException.ThrowIfNull(ticket);

            List<string> errors = new List<string>();

            if (string.IsNullOrWhiteSpace(ticket.Name) ||
                ticket.Name.Trim().Length < 3)
            {
                errors.Add("Nazwa musi mieć minimum 3 znaki.");
            }

            if (string.IsNullOrWhiteSpace(ticket.Description) ||
                ticket.Description.Trim().Length < 10)
            {
                errors.Add("Opis musi mieć minimum 10 znaków.");
            }

            if (!ticket.Priority.HasValue ||
                !Enum.IsDefined(typeof(TicketPriority), ticket.Priority.Value))
            {
                errors.Add("Wybierz poprawny priorytet.");
            }

            return errors;
        }
    }
}