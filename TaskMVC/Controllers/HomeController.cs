using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TaskMVC.Models;

namespace TaskMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public ViewResult BookAppointment()
        {
            List<Doctor> doctors = new()
            {
                new Doctor(1, "Martin Kelly","/Images/doctor1.jpg", "Cardiology"),
                new Doctor(2, "Sesko Brown", "/Images/doctor2.jpg", "Dermatology"),
                new Doctor(3, "James Smith", "/Images/doctor3.jpg", "Neurology")
            };

            return View(model: doctors);
        }
        public ViewResult CompleteAppointment()
        {
            return View();
        }
        public ViewResult ReservationsManagement()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
