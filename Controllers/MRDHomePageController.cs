using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using System.Text.Json.Nodes;

namespace MRDHomePage.Controllers
{
    public class MRDHomePageController : Controller
    {
        public async Task<IActionResult> Index()
        {
            var page = "home";
            var resultObj = await ConnectionModel.fnLoadMeta(page);
            var result = resultObj as Newtonsoft.Json.Linq.JObject;

            if (result != null && result["ErrCode"]?.ToString() == "1")
            {
                ViewBag.Title = result["Title"]?.ToString() ?? "MATSUYA R&D | Home";
                ViewBag.Description = result["Desc"]?.ToString() ?? "MATSUYA R&D is a leading company providing high-tech R&D and manufacturing solutions. Discover our advanced products and services.";
                ViewBag.OGImage = result["Image"]?.ToString() ?? "login.png";
                ViewBag.CanonicalTag = result["CanonicalTag"]?.ToString();
                ViewBag.Robots = result["Index"]?.ToString() ?? "index";

                ViewData["Title"] = ViewBag.Title;
                ViewData["Description"] = ViewBag.Description;
                ViewData["OGImage"] = ViewBag.OGImage;
                ViewData["CanonicalTag"] = ViewBag.CanonicalTag;
                ViewData["Robots"] = ViewBag.Robots;

                var redirect = result["Redirect"]?.ToString() ?? "";
                var redirectUrl = result["RedirectUrl"]?.ToString() ?? "";

                if (redirect == "301" && !string.IsNullOrEmpty(redirectUrl))
                    return RedirectPermanent(redirectUrl);

                if (redirect == "302" && !string.IsNullOrEmpty(redirectUrl))
                    return Redirect(redirectUrl);
            }
            else
            {
                ViewData["Title"] = "MATSUYA R&D | Home";
                ViewData["Description"] = "MATSUYA R&D is a leading company providing high-tech R&D and manufacturing solutions. Discover our advanced products and services.";
                ViewData["OGImage"] = "login.png";
                ViewData["CanonicalTag"] = "";
                ViewData["Robots"] = "index";
            }
            return View();
        }
        public async Task<IActionResult> EditIndex()
        {
            var page = "edithome";
            var resultObj = await ConnectionModel.fnLoadMeta(page);
            var result = resultObj as Newtonsoft.Json.Linq.JObject;

            if (result != null && result["ErrCode"]?.ToString() == "1")
            {
                ViewBag.Title = result["Title"]?.ToString() ?? "MATSUYA R&D | Home";
                ViewBag.Description = result["Desc"]?.ToString() ?? "MATSUYA R&D is a leading company providing high-tech R&D and manufacturing solutions. Discover our advanced products and services.";
                ViewBag.OGImage = result["Image"]?.ToString() ?? "login.png";
                ViewBag.CanonicalTag = result["CanonicalTag"]?.ToString();
                ViewBag.Robots = result["Index"]?.ToString() ?? "index";

                ViewData["Title"] = ViewBag.Title;
                ViewData["Description"] = ViewBag.Description;
                ViewData["OGImage"] = ViewBag.OGImage;
                ViewData["CanonicalTag"] = ViewBag.CanonicalTag;
                ViewData["Robots"] = ViewBag.Robots;

                var redirect = result["Redirect"]?.ToString() ?? "";
                var redirectUrl = result["RedirectUrl"]?.ToString() ?? "";

                if (redirect == "301" && !string.IsNullOrEmpty(redirectUrl))
                    return RedirectPermanent(redirectUrl);

                if (redirect == "302" && !string.IsNullOrEmpty(redirectUrl))
                    return Redirect(redirectUrl);
            }
            else
            {
                ViewData["Title"] = "MATSUYA R&D | Home";
                ViewData["Description"] = "MATSUYA R&D is a leading company providing high-tech R&D and manufacturing solutions. Discover our advanced products and services.";
                ViewData["OGImage"] = "login.png";
                ViewData["CanonicalTag"] = "";
                ViewData["Robots"] = "index";
            }
            return View();
        }

        public IActionResult IndexVN()
        {
            return View();
        }
        public IActionResult Navbar()
        {
            return View();
        }

        public IActionResult servicePage()
        {
            return View();
        }
        public IActionResult OemPage()
        {
            return View();
        }
        public IActionResult CustomMachineryPage()
        {
            return View();
        }

        [HttpPost]
        public IActionResult fnGetDataService([FromBody] string userInput)
        {
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                var listService = new List<dynamic>
                {
                    new {
                        image = "/img/MRDHomePage/ServicePage/OEM Textile Manufacturing.jpg",
                        title = "OEM Textile Manufacturing",
                        sub_title = "We manufacture OEM technical textile products, from fabric components to specialized apparel, integrating automation and smart technologies to enhance overall performance.",
                        icon = "fas fa-puzzle-piece"
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/Automated Machinery Engineering.jpg",
                        title = "Automated Machinery Engineering",
                        sub_title = "We design and build automated machines and production lines integrating machine vision, smart robotics, IoT & AI solutions to create a unified and efficient production system.",
                        icon = "fas fa-robot"
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/Smart Factory & Management Software.png",
                        title = "Smart Factory & Management Software",
                        sub_title = "We provide software solutions for enterprises and production systems, using IoT, AI, and data traceability to connect, monitor in real time, and optimize operations.",
                        icon = "fas fa-chart-line"
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/OEM Car Seat Cover Manufacturing.jpg",
                        title = "OEM Car Seat Cover Manufacturing",
                        sub_title = "We provide OEM car seat cover manufacturing using technical textiles and modern automation, meeting global standards for precision, durability, and consistent quality.",
                        icon = "fas fa-car"
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/OEM Airbag Cushion Manufacturing.jpg",
                        title = "OEM Airbag Cushion Manufacturing",
                        sub_title = "OEM airbag cushions manufactured on multi-layer quality control lines, ensuring safety, stability, and reliable finishing that comply with international safety standards.",
                        icon = "fas fa-suitcase"
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/OEM Blood Pressure Cuff Manufacturing.jpg",
                        title = "OEM Blood Pressure Cuff Manufacturing",
                        sub_title = "OEM blood pressure cuffs manufactured through strict inspection processes, ensuring reliability, durability, and accurate measurements that meet global medical quality standards.",
                        icon = "fas fa-briefcase-medical"
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/Comprehensive OEM Manufacturing Services.jpg",
                        title = "Comprehensive OEM Manufacturing Services",
                        sub_title = "We provide comprehensive multi-industry OEM manufacturing, from components to finished products, supporting business needs in processing, assembly, and packaging.",
                        icon = "fas fa-vector-square"
                    }
                };
                var listCaseStudies = new List<dynamic>
                {
                    new {
                        image = "/img/MRDHomePage/ServicePage/Blood Pressure Cuff Manufacturing.jpg",
                        title = "Blood Pressure Cuff Manufacturing",
                        desc = "Optimizing blood pressure cuff manufacturing with strict inspection processes to ensure durability and accuracy."
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/Airbag Cushion Manufacturing.jpg",
                        title = "Airbag Cushion Manufacturing",
                        desc = "Integrating traceability and step-by-step control in airbag production to ensure consistency and automotive safety standards."
                    },
                    new {
                        image = "/img/MRDHomePage/ServicePage/Car Seat Cover Manufacturing.jpg",
                        title = "Car Seat Cover Manufacturing",
                        desc = "Applying automation and multi-stage inspection to increase speed and precision in car seat cover manufacturing."
                    }
                };
                var json_result = new
                {
                    listService,
                    listCaseStudies
                };
                return new JsonResult(new { success = true, data = json_result });
            }
            else
            {
                return new JsonResult(new { success = false, message = "Error session" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> fnGetHomePageData([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnGetHomePageData(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnGetHeaderData([FromBody] JsonObject model)
        {
            var result = await ConnectionModel.fnGetHeaderData(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnGetWidgetData([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnGetWidgetData(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnGetMetaData([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnGetMetaData(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageHeroSection([FromForm] string heroStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(heroStr);
            var result = await ConnectionModel.fnEditHomePageHeroSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageWeSection([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnEditHomePageWeSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageServiceSection([FromForm] string serviceStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(serviceStr);
            var result = await ConnectionModel.fnEditHomePageServiceSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageProductSection([FromForm] string productStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(productStr);
            var result = await ConnectionModel.fnEditHomePageProductSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageWhyChooseSection([FromForm] string whyChooseStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(whyChooseStr);
            var result = await ConnectionModel.fnEditHomePageWhyChooseSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageStrategicSection([FromForm] string strategicStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(strategicStr);
            var result = await ConnectionModel.fnEditHomePageStrategicSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageCertificateSection([FromForm] string certificateStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(certificateStr);
            var result = await ConnectionModel.fnEditHomePageCertificateSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHomePageNewsSection([FromForm] string newsStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(newsStr);
            var result = await ConnectionModel.fnEditHomePageNewsSection(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditFooter([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnEditFooter(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditHeader([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnEditHeader(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditWidget([FromBody] JsonObject Jmodel)
        {
            var model = JObject.Parse(Jmodel.ToJsonString());
            var result = await ConnectionModel.fnEditWidget(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }

        [HttpPost]
        public async Task<IActionResult> fnEditMeta([FromForm] string metaStr, [FromForm] List<IFormFile> images)
        {
            List<string> savedImageNames = new List<string>();
            string uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/MRDHomePage/HomePage");
            if (!Directory.Exists(uploadFolder))
                Directory.CreateDirectory(uploadFolder);
            if (images != null && images.Count > 0)
            {
                foreach (var file in images)
                {
                    if (file == null) { continue; }
                    string extension = Path.GetExtension(file.FileName).ToLower();
                    if (extension != ".jpg" && extension != ".png")
                    {
                        var resultError = new JObject
                        {
                            ["ErrCode"] = "0",
                            ["ErrMsg"] = "Only .png/.jpg file!"
                        };
                        return Content(JsonConvert.SerializeObject(resultError), "application/json", Encoding.UTF8);
                    }
                    string filePathSave = Path.Combine(uploadFolder, file.FileName);
                    using (var stream = new FileStream(filePathSave, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                }
            }
            var model = JObject.Parse(metaStr);
            var result = await ConnectionModel.fnEditMeta(model);
            return Content(JsonConvert.SerializeObject(result), "application/json", Encoding.UTF8);
        }
    }
}