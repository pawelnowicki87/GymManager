
using GymManager.Application.Contacts.Commands;
using GymManager.Application.Tickets.Commands.AddTicket;
using GymManager.Models;
using GymManager.UI.Controllers;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymManager.Controllers
{
    public class HomeController : BaseController
    {
        private readonly ILogger _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        public async Task<IActionResult> Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View(new SendContactEmailCommand());
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Contact(SendContactEmailCommand command)
        {
            await Mediator.Send(command);

            return RedirectToAction("Contact");
        }
    }
}
