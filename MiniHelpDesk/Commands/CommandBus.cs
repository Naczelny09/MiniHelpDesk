
namespace MiniHelpDesk.Commands
{
    /// <summary>
    /// Przekazuje polecenia do odpowiednich handlerów.
    /// </summary>
    public class CommandBus
    {
        private readonly AddTicketHandler _addHandler;
        private readonly UpdateTicketHandler _updateHandler;
        private readonly DeleteTicketHandler _deleteHandler;

        public CommandBus(
            AddTicketHandler addHandler,
            UpdateTicketHandler updateHandler,
            DeleteTicketHandler deleteHandler)
        {
            _addHandler = addHandler;
            _updateHandler = updateHandler;
            _deleteHandler = deleteHandler;
        }

        public void Send(AddTicketCommand command)
        {
            _addHandler.Handle(command);
        }

        public void Send(UpdateTicketCommand command)
        {
            _updateHandler.Handle(command);
        }

        public void Send(DeleteTicketCommand command)
        {
            _deleteHandler.Handle(command);
        }
    }
}
