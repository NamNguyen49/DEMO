using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;

namespace MRDUIUX.Controllers
{
    public class Fullcalendar : Controller
    {
        public IActionResult Index()
        {
            return View();
        }



    }
}