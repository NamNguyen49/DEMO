using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System;
// 💡 USING CẦN THIẾT ĐỂ KẾT NỐI VỚI IChatbotKnowledgeService
using MRDUIUX.Services; // Đảm bảo namespace này khớp với file Service

namespace MRDUIUX.Controllers // 💡 Controller Namespace
{
    public class ChatBotController : Controller
    {
        private readonly IChatbotKnowledgeService _knowledgeService;

        // Dependency Injection
        public ChatBotController(IChatbotKnowledgeService knowledgeService)
        {
            _knowledgeService = knowledgeService;
        }

        // Trang chính
        public async Task<IActionResult> Index()
        {
            // Load kiến thức khi trang được tải lần đầu hoặc khi Service được khởi tạo
            await _knowledgeService.LoadKnowledgeAsync();
            return View();
        }

        // API để xử lý câu hỏi từ Client (AJAX post đến /ChatBot/Ask)
        [HttpPost]
        public IActionResult Ask([FromForm] string question)
        {
            // Tải lại kiến thức mỗi lần hỏi (để bắt kịp thay đổi sau khi dạy) - có thể tối ưu hơn
            // Dùng .Wait() để đồng bộ hóa
            _knowledgeService.LoadKnowledgeAsync().Wait();

            var (answer, isKnown) = _knowledgeService.FindAnswer(question);

            // Trả về kết quả dưới dạng JSON object
            return Json(new { Answer = answer, IsKnown = isKnown });
        }

        // API để xử lý việc dạy từ Client (AJAX post đến /ChatBot/Teach)
        [HttpPost]
        public async Task<IActionResult> Teach([FromForm] string question, [FromForm] string answer)
        {
            if (string.IsNullOrWhiteSpace(question) || string.IsNullOrWhiteSpace(answer))
            {
                return Json(new { Success = false, Message = "Câu hỏi và câu trả lời không được để trống." });
            }

            var success = await _knowledgeService.SaveNewPairAsync(question, answer);

            return Json(new { Success = success, Message = success ? "Thành công" : "Lỗi Server khi ghi file." });
        }
    }
}