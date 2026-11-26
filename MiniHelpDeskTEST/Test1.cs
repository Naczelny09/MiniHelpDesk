
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MiniHelpDesk.Models;
using MiniHelpDesk.Services;
using System.ComponentModel;

namespace MiniHelpDeskTEST
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void Validate_EmptyName_ReturnsError()
        {
            var ticket = new Ticket
            {
                Name = "",
                Description = "Opis problemu testowego",
                Priority = TicketPriority.Wysoki
            };

            var errors = TicketValidator.Validate(ticket);

            Assert.IsTrue(errors.Count > 0);
        }

        [TestMethod]
        public void Validate_CorrectTicket_ReturnsNoErrors()
        {
            var ticket = new Ticket
            {
                Name = "Problem z drukarką",
                Description = "Drukarka nie odpowiada na polecenia.",
                Priority = TicketPriority.Wysoki
            };

            var errors = TicketValidator.Validate(ticket);

            Assert.AreEqual(0, errors.Count);
        }

        [TestMethod]
        public void Validate_TooShortDescription_ReturnsError()
        {
            var ticket = new Ticket
            {
                Name = "Problem",
                Description = "Za krótki",
                Priority = TicketPriority.Wysoki
            };

            var errors = TicketValidator.Validate(ticket);

            Assert.IsTrue(errors.Count > 0);
        }

        [TestMethod]
        public void Validate_MissingPriority_ReturnsError()
        {
            var ticket = new Ticket
            {
                Name = "Problem z komputerem",
                Description = "Komputer nie chce się uruchomić.",
                Priority = null
            };

            var errors = TicketValidator.Validate(ticket);

            Assert.IsTrue(errors.Count > 0);
        }

        [TestMethod]
        public void Ticket_StatusChanged_RaisesPropertyChanged()
        {
            var ticket = new Ticket();
            bool eventRaised = false;

            ticket.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName == nameof(Ticket.Status))
                {
                    eventRaised = true;
                }
            };

            ticket.Status = TicketStatus.WTrakcie;

            Assert.IsTrue(eventRaised);
        }
    }
}
