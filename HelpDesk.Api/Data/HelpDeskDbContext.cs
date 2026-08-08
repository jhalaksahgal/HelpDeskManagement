using Microsoft.EntityFrameworkCore;
using HelpDesk.Api.Models;
using System;

namespace HelpDesk.Api.Data
{
    public class HelpDeskDbContext : DbContext
    {
        public HelpDeskDbContext(DbContextOptions<HelpDeskDbContext> options) : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ticket>().HasData(
                new Ticket
                {
                    Id = 1,
                    Title = "VPN Access Issue",
                    Description = "Unable to connect to company VPN from home office network.",
                    Priority = "High",
                    Status = "Open",
                    RaisedBy = "Jhalak Sahgal (IN26011376)",
                    CreatedDate = new DateTime(2026, 8, 1, 10, 30, 0)
                },
                new Ticket
                {
                    Id = 2,
                    Title = "Software License Request",
                    Description = "Requesting Microsoft Visual Studio Enterprise 2026 license.",
                    Priority = "Medium",
                    Status = "In Progress",
                    RaisedBy = "Jhalak Sahgal (IN26011376)",
                    CreatedDate = new DateTime(2026, 8, 3, 14, 15, 0)
                },
                new Ticket
                {
                    Id = 3,
                    Title = "Monitor Flicker Problem",
                    Description = "Secondary monitor flickers randomly when connected via DisplayPort.",
                    Priority = "Low",
                    Status = "Closed",
                    RaisedBy = "Jhalak Sahgal (IN26011376)",
                    CreatedDate = new DateTime(2026, 8, 5, 9, 0, 0)
                },
                new Ticket
                {
                    Id = 4,
                    Title = "Password Reset Assistance",
                    Description = "Account locked out due to multiple invalid password attempts.",
                    Priority = "High",
                    Status = "Open",
                    RaisedBy = "Alex Morgan",
                    CreatedDate = new DateTime(2026, 8, 7, 11, 45, 0)
                }
            );
        }
    }
}
