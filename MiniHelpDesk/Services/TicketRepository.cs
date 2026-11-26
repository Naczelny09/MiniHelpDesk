
using System;
using System.Collections.ObjectModel;
using System.Linq;
using MiniHelpDesk.Models;

namespace MiniHelpDesk.Services
{
    /// <summary>
    /// Przechowuje zgłoszenia w pamięci aplikacji.
    /// Udostępnia operacje dodawania, odczytu,
    /// aktualizacji i usuwania zgłoszeń.
    /// </summary>
    public class TicketRepository
    {
        private readonly ObservableCollection<Ticket> _tickets = new();

        /// <summary>
        /// Lista zgłoszeń obserwowana przez interfejs użytkownika.
        /// </summary>
        public ReadOnlyObservableCollection<Ticket> Tickets { get; }

        public TicketRepository()
        {
            Tickets = new ReadOnlyObservableCollection<Ticket>(_tickets);
        }

        /// <summary>
        /// Dodaje nowe zgłoszenie.
        /// </summary>
        public void Add(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            if (_tickets.Any(t => t.Id == ticket.Id))
                throw new InvalidOperationException("Takie zgłoszenie już istnieje.");

            _tickets.Add(ticket);
        }

        /// <summary>
        /// Wyszukuje zgłoszenie po identyfikatorze.
        /// </summary>
        public Ticket? GetById(Guid id)
        {
            return _tickets.FirstOrDefault(t => t.Id == id);
        }

        /// <summary>
        /// Aktualizuje istniejące zgłoszenie.
        /// </summary>
        public void Update(Ticket ticket)
        {
            if (ticket == null)
                throw new ArgumentNullException(nameof(ticket));

            var existing = GetById(ticket.Id);

            if (existing == null)
                throw new InvalidOperationException("Nie znaleziono zgłoszenia.");

            existing.Name = ticket.Name;
            existing.Description = ticket.Description;
            existing.Priority = ticket.Priority;
            existing.Status = ticket.Status;
        }

        /// <summary>
        /// Usuwa zgłoszenie.
        /// </summary>
        public bool Remove(Guid id)
        {
            var ticket = GetById(id);

            if (ticket == null)
                return false;

            return _tickets.Remove(ticket);
        }
    }
}
