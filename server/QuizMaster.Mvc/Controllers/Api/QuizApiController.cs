using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Mvc.Data;
using QuizMaster.Mvc.Models;

namespace QuizMaster.Mvc.Controllers.Api;

[ApiController]
[Route("api/quizzes")]
public class QuizApiController : ControllerBase
{
    private readonly AppDbContext _db;

    public QuizApiController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/quizzes
    [HttpGet]
    public async Task<IActionResult> GetQuizzes()
    {
        var quizzes = await _db.Quizzes
            .OrderBy(q => q.Title)
            .Select(q => new
            {
                q.Id,
                q.Title,
                q.Description,
                q.Category,
                q.Emoji,
                Difficulty = q.Difficulty.ToString(),
                QuestionCount = q.Questions.Count,
                PlaysCount = q.Results.Count,
            })
            .ToListAsync();
        return Ok(quizzes);
    }

    // GET /api/quizzes/5/play
    // Returns the quiz with questions and answers, but WITHOUT the IsCorrect flags.
    [HttpGet("{id}/play")]
    public async Task<IActionResult> GetPlayQuiz(int id)
    {
        var quiz = await _db.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null)
        {
            return NotFound();
        }

        var dto = new
        {
            quiz.Id,
            quiz.Title,
            quiz.Description,
            quiz.Category,
            quiz.Emoji,
            Difficulty = quiz.Difficulty.ToString(),
            Questions = quiz.Questions.OrderBy(q => q.Id).Select(q => new
            {
                q.Id,
                q.Text,
                Answers = q.Answers.OrderBy(a => a.Id).Select(a => new
                {
                    a.Id,
                    a.Text,
                }),
            }),
        };
        return Ok(dto);
    }

    public record SubmitAnswer(int QuestionId, int AnswerId);

    public record SubmitRequest(string PlayerName, List<SubmitAnswer> Answers);

    // POST /api/quizzes/5/submit
    // Body: { "playerName": "...", "answers": [{ "questionId": 1, "answerId": 2 }, ...] }
    [HttpPost("{id}/submit")]
    public async Task<IActionResult> Submit(int id, SubmitRequest request)
    {
        var quiz = await _db.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null)
        {
            return NotFound();
        }

        var chosenByQuestion = (request.Answers ?? new List<SubmitAnswer>())
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.First().AnswerId);

        var score = 0;
        var correctAnswerIds = new List<object>();
        foreach (var question in quiz.Questions)
        {
            var correct = question.Answers.FirstOrDefault(a => a.IsCorrect);
            if (correct == null)
            {
                continue;
            }

            correctAnswerIds.Add(new { questionId = question.Id, answerId = correct.Id });
            if (chosenByQuestion.TryGetValue(question.Id, out var chosen) && chosen == correct.Id)
            {
                score++;
            }
        }

        var totalQuestions = quiz.Questions.Count;
        var result = new QuizResult
        {
            QuizId = quiz.Id,
            PlayerName = string.IsNullOrWhiteSpace(request.PlayerName) ? "Anonymous" : request.PlayerName.Trim(),
            Score = score,
            TotalQuestions = totalQuestions,
            TakenAt = DateTime.Now,
        };
        _db.QuizResults.Add(result);
        await _db.SaveChangesAsync();

        var leaderboard = await GetLeaderboardEntries(id);

        return Ok(new
        {
            score,
            totalQuestions,
            percentage = totalQuestions == 0 ? 0 : Math.Round(score * 100.0 / totalQuestions, 1),
            correctAnswerIds,
            leaderboard,
            resultId = result.Id,
        });
    }

    // GET /api/quizzes/5/leaderboard
    [HttpGet("{id}/leaderboard")]
    public async Task<IActionResult> GetLeaderboard(int id)
    {
        if (!await _db.Quizzes.AnyAsync(q => q.Id == id))
        {
            return NotFound();
        }
        return Ok(await GetLeaderboardEntries(id));
    }

    private async Task<List<object>> GetLeaderboardEntries(int quizId)
    {
        return await _db.QuizResults
            .Where(r => r.QuizId == quizId)
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.TakenAt)
            .Take(10)
            .Select(r => (object)new
            {
                r.Id,
                r.PlayerName,
                r.Score,
                r.TotalQuestions,
                r.TakenAt,
            })
            .ToListAsync();
    }
}
