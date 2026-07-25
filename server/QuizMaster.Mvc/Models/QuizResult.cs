namespace QuizMaster.Mvc.Models;

public class QuizResult
{
    public int Id { get; set; }
    public int QuizId { get; set; }
    public string PlayerName { get; set; } = string.Empty;
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public DateTime TakenAt { get; set; }
    public Quiz? Quiz { get; set; }
}
