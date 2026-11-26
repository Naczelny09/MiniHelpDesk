
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MiniHelpDesk.Models
{
    /// <summary>
    /// Określa priorytet zgłoszenia.
    /// </summary>
    public enum TicketPriority
    {
        Niski,
        Średni,
        Wysoki
    }

    /// <summary>
    /// Określa status zgłoszenia.
    /// </summary>
    public enum TicketStatus
    {
        Nowe,
        WTrakcie,
        Zamknięte
    }

    /// <summary>
    /// Reprezentuje zgłoszenie techniczne.
    /// Informuje obserwatorów o zmianach właściwości.
    /// </summary>
    public class Ticket : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string _name = string.Empty;
        private string _description = string.Empty;
        private TicketPriority? _priority;
        private TicketStatus _status = TicketStatus.Nowe;

        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name
        {
            get => _name;
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (_description != value)
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }
        }

        public TicketPriority? Priority
        {
            get => _priority;
            set
            {
                if (_priority != value)
                {
                    _priority = value;
                    OnPropertyChanged();
                }
            }
        }

        public TicketStatus Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Powiadamia obserwatorów o zmianie właściwości.
        /// </summary>
        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
