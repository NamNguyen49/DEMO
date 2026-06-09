using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;

namespace MRDUIUX.Controllers
{
    public class MRDRequestVTT : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }
         public IActionResult RequestDetail(int id)
        {
            return View();
        }

        public IActionResult Process()
        {
            return View();
        }
        public IActionResult System()
        {
            return View();
        }



    }
}