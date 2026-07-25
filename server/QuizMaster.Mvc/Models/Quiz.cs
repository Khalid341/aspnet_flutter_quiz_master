namespace QuizMaster.Mvc.Models;

public enum Difficulty
{
    Easy,
    Medium,
    Hard
}

public class Quiz
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public Difficulty Difficulty { get; set; }
    public List<Question> Questions { get; set; } = new();
    public List<QuizResult> Results { get; set; } = new();
}
