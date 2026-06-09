using Microsoft.AspNetCore.Mvc;
using MRDUIUX.Models;
using System.Diagnostics;
using System.Text.Json;

namespace MRDUIUX.Controllers
{
    public class MRDEvaluation : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Evaluate(string mode = "create", string userName = null)
        {
            var evaluationModel = new EvaluationModel();

            if (mode == "create")
            {
                // Mode tạo mới - hiển thị thông tin người tạo đánh giá
                evaluationModel.IsNewEvaluation = true;
                evaluationModel.UserName = "NamNguyen"; // Người tạo đánh giá
                evaluationModel.CreatedDate = DateTime.Now;
                evaluationModel.EvaluationId = 0;
                evaluationModel.Department = "MIC - Matsuya Innovation Center";
                evaluationModel.Rank = "M1 - Nhân viên";
                evaluationModel.Status = "Đang xử lý";

                // Dữ liệu tĩnh cho tạo mới
                // evaluationModel.Questions = GetStaticQuestions(); // XÓA toàn bộ hàm GetStaticQuestions và GetStaticCategories
                // evaluationModel.Categories = GetStaticCategories();
            }
            else if (mode == "view" && !string.IsNullOrEmpty(userName))
            {
                // Mode xem đánh giá của người khác
                evaluationModel.IsNewEvaluation = false;
                // Lấy dữ liệu từ file JSON
                var evaluations = GetEvaluationsFromJson();
                var evaluationData = evaluations.FirstOrDefault(e => e.UserName == userName);
                if (evaluationData != null)
                {
                    evaluationModel.UserName = evaluationData.UserName;
                    evaluationModel.CreatedDate = evaluationData.CreatedDate;
                    evaluationModel.Questions = evaluationData.Questions;
                    evaluationModel.Categories = new List<CategoryModel>(); // Đã xóa GetStaticCategories
                    evaluationModel.Department = evaluationData.Department;
                    evaluationModel.Rank = evaluationData.Rank;
                    evaluationModel.Status = evaluationData.Status;
                }
            }

            return View("Evaluate", evaluationModel);
        }

        // Helper methods cho dữ liệu tĩnh
        // XÓA toàn bộ hàm GetStaticQuestions và GetStaticCategories

        private List<EvaluationModel> GetEvaluationsFromJson()
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "data", "sample_evaluations.json");
            var json = System.IO.File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<EvaluationModel>>(json) ?? new List<EvaluationModel>();
        }

        public IActionResult Settings()
        {
            return View();
        }

        public IActionResult Profile()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult Statistics()
        {
            return View();
        }

        public IActionResult Export()
        {
            return View();
        }

        public IActionResult Ranks()
        {
            return View();
        }

        public IActionResult Content()
        {
            return View();
        }

        public IActionResult Flow()
        {
            return View();
        }

        public IActionResult Users()
        {
            return View();
        }

        public IActionResult Help()
        {
            return View();
        }
        public IActionResult RanksDetail()
        {
            return View();
        }
        public IActionResult ContentDetail()
        {
            return View();
        }
    }
}