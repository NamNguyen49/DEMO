using Microsoft.AspNetCore.Hosting;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System; // Cần cho Environment.NewLine và Directory.CreateDirectory

// Đặt trong namespace MRDUIUX.Services để Controller có thể import
namespace MRDUIUX.Services
{
    // Định nghĩa giao diện (Interface)
    public interface IChatbotKnowledgeService
    {
        Task LoadKnowledgeAsync();
        (string Answer, bool IsKnown) FindAnswer(string question);
        Task<bool> SaveNewPairAsync(string question, string answer);
    }

    // Định nghĩa mô hình lưu trữ
    public class QAPair
    {
        public string Question { get; set; }
        public string Answer { get; set; }
    }

    // Triển khai Service
    public class ChatbotKnowledgeService : IChatbotKnowledgeService
    {
        private readonly string _filePath;
        // Dùng ConcurrentDictionary để lưu kiến thức trong bộ nhớ (cache)
        private ConcurrentDictionary<string, QAPair> _knowledgeCache;

        public ChatbotKnowledgeService(IWebHostEnvironment env)
        {
            // Đường dẫn tuyệt đối đến file knowledge.txt trong thư mục App_Data
            var contentRootPath = env.ContentRootPath;
            // Sử dụng Path.Combine an toàn hơn
            _filePath = Path.Combine(contentRootPath, "App_Data", "knowledge.txt");
            _knowledgeCache = new ConcurrentDictionary<string, QAPair>();

            // Đảm bảo thư mục App_Data tồn tại
            // Sử dụng null conditional để tránh lỗi nếu Path.GetDirectoryName trả về null
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath) ?? contentRootPath);
        }

        public async Task LoadKnowledgeAsync()
        {
            _knowledgeCache.Clear();

            if (File.Exists(_filePath))
            {
                var lines = await File.ReadAllLinesAsync(_filePath);
                foreach (var line in lines)
                {
                    // Format file: Q | A
                    var parts = line.Split('|', 2);
                    if (parts.Length == 2)
                    {
                        var q = parts[0].Trim();
                        var a = parts[1].Trim();
                        var qNorm = Normalize(q);

                        // Thêm vào cache
                        _knowledgeCache.TryAdd(qNorm, new QAPair { Question = q, Answer = a });
                    }
                }
            }
        }

        // Tìm kiếm câu trả lời
        public (string Answer, bool IsKnown) FindAnswer(string question)
        {
            var qNorm = Normalize(question);

            // 1. Exact Match (phù hợp chính xác)
            if (_knowledgeCache.TryGetValue(qNorm, out var pair))
            {
                return (pair.Answer, true);
            }

            // 2. Fallback: Nếu không tìm thấy
            return ("Mình chưa biết câu trả lời cho câu đó. Bạn muốn dạy mình trả lời không? (gõ: **dạy: <câu trả lời>**)", false);
        }

        // Ghi cặp Q&A mới vào file và cập nhật cache
        public async Task<bool> SaveNewPairAsync(string question, string answer)
        {
            try
            {
                var qNorm = Normalize(question);
                var newPair = new QAPair { Question = question, Answer = answer };

                // Cập nhật hoặc thêm vào Cache
                _knowledgeCache.AddOrUpdate(qNorm, newPair, (key, existingVal) => newPair);

                // Định dạng để ghi vào file
                var line = $"{question.Trim()} | {answer.Trim()}";

                // Ghi vào cuối file (append)
                await File.AppendAllTextAsync(_filePath, line + Environment.NewLine);
                return true;
            }
            catch (Exception ex)
            {
                // Nên log lỗi ra console hoặc hệ thống logging
                Console.WriteLine($"Error saving QA pair: {ex.Message}");
                return false;
            }
        }

        // Hàm chuẩn hóa câu hỏi
        private string Normalize(string s)
        {
            return s
                .ToLower()
                .Replace("\"", "").Replace("'", "").Replace("“", "").Replace("”", "")
                .Replace("(", "").Replace(")", "").Replace("{", "").Replace("}", "")
                .Replace("[", "").Replace("]", "")
                .Replace(",", "").Replace(".", "").Replace("?", "").Replace("!", "")
                .Replace(":", "").Replace(";", "").Replace("/", "").Replace("\\", "")
                .Trim();
        }
    }
}