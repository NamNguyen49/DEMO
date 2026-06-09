using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;

namespace MRDUIUX.Controllers
{
    public class POS : Controller
    {
        public IActionResult Home()
        {
            return View();
        }
        public IActionResult Manager()
        {
            return View();
        }


    }
}