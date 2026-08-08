using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using HelpDesk.Mvc.Models;
using HelpDesk.Mvc.Services;

namespace HelpDesk.Mvc.Controllers
{
    public class TicketController : Controller
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        public async Task<IActionResult> Index()
        {
            var tickets = await _ticketService.GetAllTicketsAsync();

            var viewModel = new DashboardViewModel
            {
                TotalTickets = tickets.Count,
                OpenTickets = tickets.Count(t => t.Status.Equals("Open", System.StringComparison.OrdinalIgnoreCase)),
                InProgressTickets = tickets.Count(t => t.Status.Equals("In Progress", System.StringComparison.OrdinalIgnoreCase)),
                ClosedTickets = tickets.Count(t => t.Status.Equals("Closed", System.StringComparison.OrdinalIgnoreCase)),
                RecentTickets = tickets.OrderByDescending(t => t.CreatedDate).Take(5).ToList(),
                StudentName = "Jhalak Sahgal",
                StudentId = "IN26011376"
            };

            return View(viewModel);
        }

        public async Task<IActionResult> All()
        {
            var tickets = await _ticketService.GetAllTicketsAsync();
            return View(tickets);
        }

        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket with ID #{id} not found.";
                return RedirectToAction(nameof(All));
            }
            return View(ticket);
        }

        public IActionResult Create()
        {
            var ticket = new TicketViewModel
            {
                Status = "Open",
                RaisedBy = "Jhalak Sahgal (IN26011376)",
                Priority = "Medium"
            };
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TicketViewModel ticket)
        {
            ticket.Status = "Open";

            if (ModelState.IsValid)
            {
                var success = await _ticketService.CreateTicketAsync(ticket);
                if (success)
                {
                    TempData["SuccessMessage"] = "Ticket created successfully!";
                    return RedirectToAction(nameof(All));
                }
                ModelState.AddModelError("", "Failed to create ticket. Please ensure the Web API service is running.");
            }
            return View(ticket);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket with ID #{id} not found.";
                return RedirectToAction(nameof(All));
            }
            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TicketViewModel ticket)
        {
            if (id != ticket.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var success = await _ticketService.UpdateTicketAsync(id, ticket);
                if (success)
                {
                    TempData["SuccessMessage"] = $"Ticket #{id} updated successfully!";
                    return RedirectToAction(nameof(All));
                }
                ModelState.AddModelError("", "Failed to update ticket. Please ensure Web API is running.");
            }
            return View(ticket);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var ticket = await _ticketService.GetTicketByIdAsync(id);
            if (ticket == null)
            {
                TempData["ErrorMessage"] = $"Ticket with ID #{id} not found.";
                return RedirectToAction(nameof(All));
            }
            return View(ticket);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var success = await _ticketService.DeleteTicketAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"Ticket #{id} deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = $"Failed to delete ticket #{id}.";
            }
            return RedirectToAction(nameof(All));
        }

        public async Task<IActionResult> Filter(string? status)
        {
            var selectedStatus = string.IsNullOrWhiteSpace(status) ? "All" : status;
            var filterModel = new FilterViewModel
            {
                SelectedStatus = selectedStatus
            };

            if (selectedStatus.Equals("All", System.StringComparison.OrdinalIgnoreCase))
            {
                filterModel.Tickets = await _ticketService.GetAllTicketsAsync();
            }
            else
            {
                filterModel.Tickets = await _ticketService.GetTicketsByStatusAsync(selectedStatus);
            }

            return View(filterModel);
        }
    }
}
