
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MiniHelpDesk.Models;
using MiniHelpDesk.Commands;
using MiniHelpDesk.Queries;

namespace MiniHelpDesk.ViewModels
{
    /*
     * ViewModel zarządza zgłoszeniami, walidacją,
     * zmianą statusów oraz licznikami zgłoszeń.
     */
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly CommandBus _commandBus;
        private readonly GetAllTicketsHandler _getAllHandler;

        private Ticket? _selectedTicket;
        private string _name = "";
        private string _description = "";
        private TicketPriority? _priority = TicketPriority.Średni;
        private TicketStatus _selectedStatus = TicketStatus.Nowe;
        private bool _showValidationErrors;

        public ObservableCollection<Ticket> Tickets { get; } = new();

        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged();
                RefreshValidationMessages();
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                _description = value;
                OnPropertyChanged();
                RefreshValidationMessages();
            }
        }

        public TicketPriority? Priority
        {
            get => _priority;
            set
            {
                _priority = value;
                OnPropertyChanged();
                RefreshValidationMessages();
            }
        }

        public TicketStatus SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                if (_selectedStatus == value)
                    return;

                _selectedStatus = value;
                OnPropertyChanged();

                if (SelectedTicket != null)
                {
                    SelectedTicket.Status = value;

                    try
                    {
                        _commandBus.Send(
                            new UpdateTicketCommand(SelectedTicket));
                    }
                    catch (ArgumentException)
                    {
                        // Status nie został zapisany, jeśli walidacja go odrzuciła.
                    }
                }

                RefreshCounters();
            }
        }

        public Ticket? SelectedTicket
        {
            get => _selectedTicket;
            set
            {
                _selectedTicket = value;
                OnPropertyChanged();

                if (value != null)
                {
                    Name = value.Name;
                    Description = value.Description;
                    Priority = value.Priority;
                    _selectedStatus = value.Status;
                    OnPropertyChanged(nameof(SelectedStatus));
                }
            }
        }

        public Array Priorities =>
            Enum.GetValues(typeof(TicketPriority));

        public Array Statuses =>
            Enum.GetValues(typeof(TicketStatus));

        public int TotalTickets => Tickets.Count;

        public int UnclosedTickets =>
            Tickets.Count(t => t.Status != TicketStatus.Zamknięte);

        public string NameError =>
            !_showValidationErrors || Name.Trim().Length >= 3
                ? ""
                : "Nazwa musi mieć co najmniej 3 znaki.";

        public string DescriptionError =>
            !_showValidationErrors || Description.Trim().Length >= 10
                ? ""
                : "Opis musi mieć co najmniej 10 znaków.";

        public string PriorityError =>
            !_showValidationErrors || Priority.HasValue
                ? ""
                : "Wybierz priorytet zgłoszenia.";

        public bool HasNameError => !string.IsNullOrEmpty(NameError);
        public bool HasDescriptionError =>
            !string.IsNullOrEmpty(DescriptionError);
        public bool HasPriorityError =>
            !string.IsNullOrEmpty(PriorityError);

        public ICommand AddCommand { get; }
        public ICommand UpdateCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ClearCommand { get; }

        /*
         * Inicjalizuje ViewModel i pobiera potrzebne usługi.
         */
        public MainViewModel(
            CommandBus commandBus,
            GetAllTicketsHandler getAllHandler)
        {
            _commandBus = commandBus;
            _getAllHandler = getAllHandler;

            AddCommand = new Command(AddTicket);
            UpdateCommand = new Command(UpdateTicket);
            DeleteCommand = new Command(DeleteTicket);
            ClearCommand = new Command(ClearForm);

            Tickets.CollectionChanged += (_, _) => RefreshCounters();

            LoadTickets();
        }

        /*
         * Sprawdza poprawność danych formularza.
         */
        private bool ValidateForm()
        {
            _showValidationErrors = true;
            RefreshValidationMessages();

            return !HasNameError
                && !HasDescriptionError
                && !HasPriorityError;
        }

        /*
         * Odświeża komunikaty walidacji.
         */
        private void RefreshValidationMessages()
        {
            OnPropertyChanged(nameof(NameError));
            OnPropertyChanged(nameof(DescriptionError));
            OnPropertyChanged(nameof(PriorityError));
            OnPropertyChanged(nameof(HasNameError));
            OnPropertyChanged(nameof(HasDescriptionError));
            OnPropertyChanged(nameof(HasPriorityError));
        }

        /*
         * Aktualizuje liczniki zgłoszeń.
         */
        private void RefreshCounters()
        {
            OnPropertyChanged(nameof(TotalTickets));
            OnPropertyChanged(nameof(UnclosedTickets));
        }

        /*
         * Pobiera zgłoszenia z repozytorium.
         */
        private void LoadTickets()
        {
            Tickets.Clear();

            foreach (var ticket in
                _getAllHandler.Handle(new GetAllTicketsQuery()))
            {
                ticket.PropertyChanged += OnTicketPropertyChanged;
                Tickets.Add(ticket);
            }

            RefreshCounters();
        }

        /*
         * Reaguje na zmianę statusu zgłoszenia.
         */
        private void OnTicketPropertyChanged(
            object? sender,
            PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(Ticket.Status))
                RefreshCounters();
        }

        /*
         * Dodaje nowe zgłoszenie.
         */
        private async void AddTicket()
        {
            if (!ValidateForm())
                return;

            var ticket = new Ticket
            {
                Name = Name,
                Description = Description,
                Priority = Priority,
                Status = TicketStatus.Nowe
            };

            try
            {
                _commandBus.Send(new AddTicketCommand(ticket));
                LoadTickets();
                ClearForm();
            }
            catch (ArgumentException ex)
            {
                await Application.Current!.Windows.First().Page!
                    .DisplayAlertAsync("Błąd walidacji", ex.Message, "OK");
            }
        }

        /*
         * Aktualizuje wybrane zgłoszenie.
         */
        private async void UpdateTicket()
        {
            if (SelectedTicket == null || !ValidateForm())
                return;

            var updatedTicket = new Ticket
            {
                Id = SelectedTicket.Id,
                Name = Name,
                Description = Description,
                Priority = Priority,
                Status = SelectedStatus
            };

            try
            {
                _commandBus.Send(new UpdateTicketCommand(updatedTicket));
                LoadTickets();
                ClearForm();
            }
            catch (ArgumentException ex)
            {
                await Application.Current!.Windows.First().Page!
                    .DisplayAlertAsync("Błąd walidacji", ex.Message, "OK");
            }
        }

        /*
         * Usuwa wybrane zgłoszenie.
         */
        private void DeleteTicket()
        {
            if (SelectedTicket == null)
                return;

            _commandBus.Send(
                new DeleteTicketCommand(SelectedTicket.Id));

            LoadTickets();
            ClearForm();
        }

        /*
         * Czyści formularz.
         */
        private void ClearForm()
        {
            _showValidationErrors = false;

            SelectedTicket = null;
            Name = "";
            Description = "";
            Priority = TicketPriority.Średni;
            SelectedStatus = TicketStatus.Nowe;

            RefreshValidationMessages();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
