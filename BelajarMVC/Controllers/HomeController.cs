using System.Diagnostics;
using BelajarMVC.Models;
using BelajarMVC.ViewModels;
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
                Id = 101,
                Name = "Fauzi",
                Branch = "CSE",
                Section = "A",
                Gender = "Male"
            };

            Address address = new Address()
            {
                Id = 101,
                City = "Jakarta",
                State = "DKI Jakarta",
                Country = "Indonesia",
                Pin = "10110"
            };

            StudentDetailsViewModel studentDetailsViewModel = new StudentDetailsViewModel()
            {
                Student = student,
                Address = address,
                Title ="Halaman Detail Murid",
                Header = "Detail Murid"
            };

            return View(studentDetailsViewModel);

        }
    }
}
