using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Mvc.Data;
using QuizMaster.Mvc.Models;

namespace QuizMaster.Mvc.Controllers;

public class QuestionsController : Controller
{
    private readonly AppDbContext _db;

    public QuestionsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: Questions?quizId=5
    public async Task<IActionResult> Index(int quizId)
    {
        var quiz = await _db.Quizzes
            .Include(q => q.Questions)
                .ThenInclude(q => q.Answers)
            .FirstOrDefaultAsync(q => q.Id == quizId);
        if (quiz == null)
        {
            return NotFound();
        }
        return View(quiz);
    }

    // GET: Questions/Create?quizId=5
    public async Task<IActionResult> Create(int quizId)
    {
        var quiz = await _db.Quizzes.FindAsync(quizId);
        if (quiz == null)
        {
            return NotFound();
        }
        ViewBag.Quiz = quiz;
        return View();
    }

    // POST: Questions/Create?quizId=5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(int quizId, string text, List<string> answerTexts, int correctIndex)
    {
        var quiz = await _db.Quizzes.FindAsync(quizId);
        if (quiz == null)
        {
            return NotFound();
        }

        var answers = answerTexts.Select(a => a.Trim()).ToList();
        if (string.IsNullOrWhiteSpace(text)
            || answers.Count != 4
            || answers.Any(string.IsNullOrEmpty)
            || correctIndex < 0
            || correctIndex > 3)
        {
            ModelState.AddModelError(string.Empty,
                "Please enter the question text, fill in exactly 4 answers and mark the correct one.");
            ViewBag.Quiz = quiz;
            return View();
        }

        var question = new Question
        {
            QuizId = quizId,
            Text = text.Trim(),
        };
        for (var i = 0; i < 4; i++)
        {
            question.Answers.Add(new Answer
            {
                Text = answers[i],
                IsCorrect = i == correctIndex,
            });
        }

        _db.Questions.Add(question);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { quizId });
    }

    // POST: Questions/Delete/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var question = await _db.Questions.FindAsync(id);
        if (question == null)
        {
            return NotFound();
        }

        var quizId = question.QuizId;
        _db.Questions.Remove(question);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index), new { quizId });
    }
}
