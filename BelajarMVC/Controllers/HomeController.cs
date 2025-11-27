using System.Diagnostics;
using BelajarMVC.Models;
using Microsoft.AspNetCore.Mvc;

namespace BelajarMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public ViewResult Details()
        {
            ViewData["Title"] = "Student Details Page";
            ViewBag.Header = "Student Details";

            Student student = new Student()
            {
                id = 101,
                Name = "Fauzi",
                Branch = "CSE",
                Section = "A",
                Gender = "Male"
            };

            return View(student);

        }
    }
}
