using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;

namespace MRDUIUX.Controllers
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

    }
}