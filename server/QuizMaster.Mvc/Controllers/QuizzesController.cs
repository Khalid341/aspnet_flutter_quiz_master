using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Mvc.Data;
using QuizMaster.Mvc.Models;

namespace QuizMaster.Mvc.Controllers;

public class QuizzesController : Controller
{
    private readonly AppDbContext _db;

    public QuizzesController(AppDbContext db)
    {
        _db = db;
    }

    // GET: Quizzes
    public async Task<IActionResult> Index()
    {
        var quizzes = await _db.Quizzes
            .Include(q => q.Questions)
            .Include(q => q.Results)
            .OrderBy(q => q.Title)
            .ToListAsync();
        return View(quizzes);
    }

    // GET: Quizzes/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var quiz = await _db.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null)
        {
            return NotFound();
        }

        ViewBag.Leaderboard = await _db.QuizResults
            .Where(r => r.QuizId == id)
            .OrderByDescending(r => r.Score)
            .ThenBy(r => r.TakenAt)
            .Take(10)
            .ToListAsync();

        return View(quiz);
    }

    // GET: Quizzes/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: Quizzes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,Description,Category,Emoji,Difficulty")] Quiz quiz)
    {
        if (ModelState.IsValid)
        {
            _db.Add(quiz);
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(quiz);
    }

    // GET: Quizzes/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var quiz = await _db.Quizzes.FindAsync(id);
        if (quiz == null)
        {
            return NotFound();
        }
        return View(quiz);
    }

    // POST: Quizzes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id)
    {
        var quiz = await _db.Quizzes.FindAsync(id);
        if (quiz == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync(quiz, "",
            q => q.Title, q => q.Description, q => q.Category, q => q.Emoji, q => q.Difficulty))
        {
            await _db.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(quiz);
    }

    // GET: Quizzes/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var quiz = await _db.Quizzes
            .Include(q => q.Questions)
            .FirstOrDefaultAsync(q => q.Id == id);
        if (quiz == null)
        {
            return NotFound();
        }
        return View(quiz);
    }

    // POST: Quizzes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var quiz = await _db.Quizzes.FindAsync(id);
        if (quiz != null)
        {
            _db.Quizzes.Remove(quiz);
            await _db.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }
}
