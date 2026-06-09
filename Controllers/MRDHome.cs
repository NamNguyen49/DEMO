using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;

namespace MRDUIUX.Controllers
{
    public class MRDHomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult TopicDetail()
        {
            return View();
        }
        public IActionResult SolutionDetail()
        {
            return View();
        }



    }
}