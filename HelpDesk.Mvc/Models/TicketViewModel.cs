using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HelpDesk.Mvc.Models
{
    public class TicketViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Priority is required")]
        public string Priority { get; set; } = "Medium";

        public string Status { get; set; } = "Open";

        [Required(ErrorMessage = "Raised By is required")]
        [Display(Name = "Raised By")]
        public string RaisedBy { get; set; } = "Jhalak Sahgal (IN26011376)";

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class DashboardViewModel
    {
        public int TotalTickets { get; set; }
        public int OpenTickets { get; set; }
        public int InProgressTickets { get; set; }
        public int ClosedTickets { get; set; }
        public List<TicketViewModel> RecentTickets { get; set; } = new();
        public string StudentName { get; set; } = "Jhalak Sahgal";
        public string StudentId { get; set; } = "IN26011376";
    }

    public class FilterViewModel
    {
        public string SelectedStatus { get; set; } = "All";
        public List<TicketViewModel> Tickets { get; set; } = new();
    }
}
