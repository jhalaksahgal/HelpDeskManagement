using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using HelpDesk.Api.Controllers;
using HelpDesk.Api.Models;
using HelpDesk.Api.Repositories;

namespace HelpDesk.Tests
{
    public class TicketControllerTests
    {
        private readonly Mock<ITicketRepository> _mockRepo;
        private readonly TicketController _controller;

        public TicketControllerTests()
        {
            _mockRepo = new Mock<ITicketRepository>();
            _controller = new TicketController(_mockRepo.Object);
        }

        [Fact]
        public async Task GetAllTickets_ReturnsOkResult_WhenTicketsExist()
        {
            var sampleTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Test Ticket 1", Priority = "High", Status = "Open", RaisedBy = "Jhalak Sahgal (IN26011376)" },
                new Ticket { Id = 2, Title = "Test Ticket 2", Priority = "Low", Status = "Closed", RaisedBy = "Jhalak Sahgal (IN26011376)" }
            };
            _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(sampleTickets);

            var result = await _controller.GetAllTickets();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Equal(2, returnTickets.Count);
        }

        [Fact]
        public async Task GetTicketById_ReturnsOkResult_WhenTicketExists()
        {
            var ticket = new Ticket { Id = 1, Title = "Test Ticket", Priority = "High", Status = "Open", RaisedBy = "Jhalak Sahgal (IN26011376)" };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(ticket);

            var result = await _controller.GetTicketById(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal(1, returnTicket.Id);
            Assert.Equal("Test Ticket", returnTicket.Title);
        }

        [Fact]
        public async Task GetTicketById_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            var result = await _controller.GetTicketById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task CreateTicket_ReturnsOkResult_WhenTicketIsCreatedSuccessfully()
        {
            var newTicket = new Ticket { Title = "New Issue", Description = "Desc", Priority = "High", Status = "Open", RaisedBy = "Jhalak Sahgal" };
            _mockRepo.Setup(repo => repo.CreateTicketAsync(It.IsAny<Ticket>())).ReturnsAsync(10);

            var result = await _controller.CreateTicket(newTicket);

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTicket = Assert.IsType<Ticket>(okResult.Value);
            Assert.Equal(10, returnTicket.Id);
        }

        [Fact]
        public async Task CreateTicket_ReturnsBadRequest_WhenTicketIsNull()
        {
            var result = await _controller.CreateTicket(null);

            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Ticket cannot be null", badRequestResult.Value);
        }

        [Fact]
        public async Task GetTicketsByStatus_ReturnsOkResult_WhenMatchingTicketsExist()
        {
            var openTickets = new List<Ticket>
            {
                new Ticket { Id = 1, Title = "Open Ticket 1", Status = "Open", Priority = "High", RaisedBy = "Jhalak Sahgal" }
            };
            _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync("Open")).ReturnsAsync(openTickets);

            var result = await _controller.GetTicketsByStatus("Open");

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Single(returnTickets);
            Assert.Equal("Open", returnTickets[0].Status);
        }

        [Fact]
        public async Task UpdateTicket_ReturnsOkResult_WhenUpdateIsSuccessful()
        {
            var existingTicket = new Ticket { Id = 1, Title = "Old Title", Status = "Open" };
            var updateTicket = new Ticket { Id = 1, Title = "Updated Title", Status = "In Progress" };

            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(existingTicket);
            _mockRepo.Setup(repo => repo.UpdateTicketAsync(It.IsAny<Ticket>())).Returns(Task.CompletedTask);

            var result = await _controller.UpdateTicket(1, updateTicket);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task UpdateTicket_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            var updateTicket = new Ticket { Id = 99, Title = "Non-existent" };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            var result = await _controller.UpdateTicket(99, updateTicket);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task DeleteTicket_ReturnsOkResult_WhenTicketIsDeletedSuccessfully()
        {
            var existingTicket = new Ticket { Id = 1, Title = "Ticket to delete" };
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(1)).ReturnsAsync(existingTicket);
            _mockRepo.Setup(repo => repo.DeleteTicketAsync(1)).Returns(Task.CompletedTask);

            var result = await _controller.DeleteTicket(1);

            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task DeleteTicket_ReturnsNotFound_WhenTicketDoesNotExist()
        {
            _mockRepo.Setup(repo => repo.GetTicketByIdAsync(99)).ReturnsAsync((Ticket?)null);

            var result = await _controller.DeleteTicket(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task GetAllTickets_ReturnsEmptyList_WhenNoTicketsExist()
        {
            _mockRepo.Setup(repo => repo.GetAllTicketsAsync()).ReturnsAsync(new List<Ticket>());

            var result = await _controller.GetAllTickets();

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Empty(returnTickets);
        }

        [Fact]
        public async Task GetTicketsByStatus_ReturnsEmptyList_WhenNoMatchingTicketsExist()
        {
            _mockRepo.Setup(repo => repo.GetTicketsByStatusAsync("Closed")).ReturnsAsync(new List<Ticket>());

            var result = await _controller.GetTicketsByStatus("Closed");

            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnTickets = Assert.IsType<List<Ticket>>(okResult.Value);
            Assert.Empty(returnTickets);
        }
    }
}
