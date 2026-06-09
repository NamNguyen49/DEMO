using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;

namespace MRDUIUX.Controllers
{
    public class MRDApprovalSystem : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Approve()
        {
            return View();
        }
         public IActionResult Process()
        {
            return View();
        }

    }
}