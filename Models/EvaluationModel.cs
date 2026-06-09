using System.ComponentModel.DataAnnotations;

namespace MRDUIUX.Models
{
    public class EvaluationModel
    {
        public int EvaluationId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public bool IsNewEvaluation { get; set; } = true;
        public string Department { get; set; } = string.Empty;
        public string Rank { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public List<QuestionModel> Questions { get; set; } = new List<QuestionModel>();
        public List<CategoryModel> Categories { get; set; } = new List<CategoryModel>();
        public double TotalScore { get; set; }
        public string Grade { get; set; } = string.Empty;
    }

    public class QuestionModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string Category { get; set; } = string.Empty;
        public int? ExistingRating { get; set; }
        public int? CurrentRating { get; set; }
    }

    public class CategoryModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}