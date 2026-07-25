using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using QuizMaster.Mvc.Data;
using QuizMaster.Mvc.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=quizmaster.db"));

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Create the database if needed and seed sample quizzes when empty.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Quizzes.Any())
    {
        SeedData(db);
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseCors();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();

static void SeedData(AppDbContext db)
{
    var science = new Quiz
    {
        Title = "Science Basics",
        Emoji = "🧪",
        Category = "Science",
        Description = "Test your knowledge of everyday science facts.",
        Difficulty = Difficulty.Easy,
        Questions =
        {
            new Question
            {
                Text = "Which planet is known as the Red Planet?",
                Answers =
                {
                    new Answer { Text = "Mars", IsCorrect = true },
                    new Answer { Text = "Venus" },
                    new Answer { Text = "Jupiter" },
                    new Answer { Text = "Mercury" },
                },
            },
            new Question
            {
                Text = "What is the chemical formula for water?",
                Answers =
                {
                    new Answer { Text = "H2O", IsCorrect = true },
                    new Answer { Text = "CO2" },
                    new Answer { Text = "O2" },
                    new Answer { Text = "NaCl" },
                },
            },
            new Question
            {
                Text = "How many legs does a spider have?",
                Answers =
                {
                    new Answer { Text = "Eight", IsCorrect = true },
                    new Answer { Text = "Six" },
                    new Answer { Text = "Ten" },
                    new Answer { Text = "Four" },
                },
            },
            new Question
            {
                Text = "Which gas do plants absorb from the air for photosynthesis?",
                Answers =
                {
                    new Answer { Text = "Carbon dioxide", IsCorrect = true },
                    new Answer { Text = "Oxygen" },
                    new Answer { Text = "Nitrogen" },
                    new Answer { Text = "Hydrogen" },
                },
            },
            new Question
            {
                Text = "What is the largest organ of the human body?",
                Answers =
                {
                    new Answer { Text = "The skin", IsCorrect = true },
                    new Answer { Text = "The liver" },
                    new Answer { Text = "The heart" },
                    new Answer { Text = "The brain" },
                },
            },
        },
        Results =
        {
            new QuizResult { PlayerName = "Ada", Score = 5, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-3) },
            new QuizResult { PlayerName = "Marie", Score = 4, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-2).AddHours(-5) },
            new QuizResult { PlayerName = "Isaac", Score = 3, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-1) },
            new QuizResult { PlayerName = "Guest", Score = 2, TotalQuestions = 5, TakenAt = DateTime.Now.AddHours(-6) },
        },
    };

    var history = new Quiz
    {
        Title = "World History",
        Emoji = "🏛️",
        Category = "History",
        Description = "How well do you know the events that shaped our world?",
        Difficulty = Difficulty.Medium,
        Questions =
        {
            new Question
            {
                Text = "In which year did World War II end?",
                Answers =
                {
                    new Answer { Text = "1945", IsCorrect = true },
                    new Answer { Text = "1939" },
                    new Answer { Text = "1918" },
                    new Answer { Text = "1950" },
                },
            },
            new Question
            {
                Text = "Who was the first President of the United States?",
                Answers =
                {
                    new Answer { Text = "George Washington", IsCorrect = true },
                    new Answer { Text = "Abraham Lincoln" },
                    new Answer { Text = "Thomas Jefferson" },
                    new Answer { Text = "John Adams" },
                },
            },
            new Question
            {
                Text = "The Great Wall was built primarily to protect which empire?",
                Answers =
                {
                    new Answer { Text = "China", IsCorrect = true },
                    new Answer { Text = "India" },
                    new Answer { Text = "Japan" },
                    new Answer { Text = "Persia" },
                },
            },
            new Question
            {
                Text = "Which ancient civilization built the pyramids of Giza?",
                Answers =
                {
                    new Answer { Text = "The Egyptians", IsCorrect = true },
                    new Answer { Text = "The Romans" },
                    new Answer { Text = "The Greeks" },
                    new Answer { Text = "The Aztecs" },
                },
            },
            new Question
            {
                Text = "In which century did the French Revolution begin?",
                Answers =
                {
                    new Answer { Text = "18th century", IsCorrect = true },
                    new Answer { Text = "17th century" },
                    new Answer { Text = "19th century" },
                    new Answer { Text = "16th century" },
                },
            },
        },
        Results =
        {
            new QuizResult { PlayerName = "Napoleon", Score = 5, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-4) },
            new QuizResult { PlayerName = "Cleo", Score = 4, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-1).AddHours(-3) },
            new QuizResult { PlayerName = "Guest", Score = 3, TotalQuestions = 5, TakenAt = DateTime.Now.AddHours(-10) },
        },
    };

    var football = new Quiz
    {
        Title = "Football Fever",
        Emoji = "⚽",
        Category = "Sports",
        Description = "A quiz for true football (soccer) fans.",
        Difficulty = Difficulty.Medium,
        Questions =
        {
            new Question
            {
                Text = "How many players does a football team have on the pitch?",
                Answers =
                {
                    new Answer { Text = "11", IsCorrect = true },
                    new Answer { Text = "9" },
                    new Answer { Text = "10" },
                    new Answer { Text = "12" },
                },
            },
            new Question
            {
                Text = "Which country won the 2018 FIFA World Cup?",
                Answers =
                {
                    new Answer { Text = "France", IsCorrect = true },
                    new Answer { Text = "Brazil" },
                    new Answer { Text = "Germany" },
                    new Answer { Text = "Argentina" },
                },
            },
            new Question
            {
                Text = "How long is a standard football match (excluding extra time)?",
                Answers =
                {
                    new Answer { Text = "90 minutes", IsCorrect = true },
                    new Answer { Text = "60 minutes" },
                    new Answer { Text = "80 minutes" },
                    new Answer { Text = "120 minutes" },
                },
            },
            new Question
            {
                Text = "What is it called when a player scores three goals in one match?",
                Answers =
                {
                    new Answer { Text = "A hat-trick", IsCorrect = true },
                    new Answer { Text = "A brace" },
                    new Answer { Text = "A triple" },
                    new Answer { Text = "A home run" },
                },
            },
            new Question
            {
                Text = "Which club is nicknamed \"The Red Devils\"?",
                Answers =
                {
                    new Answer { Text = "Manchester United", IsCorrect = true },
                    new Answer { Text = "Liverpool" },
                    new Answer { Text = "Arsenal" },
                    new Answer { Text = "Chelsea" },
                },
            },
        },
        Results =
        {
            new QuizResult { PlayerName = "Leo", Score = 5, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-2).AddHours(-2) },
            new QuizResult { PlayerName = "Cris", Score = 4, TotalQuestions = 5, TakenAt = DateTime.Now.AddDays(-1).AddHours(-8) },
            new QuizResult { PlayerName = "Kylian", Score = 4, TotalQuestions = 5, TakenAt = DateTime.Now.AddHours(-20) },
            new QuizResult { PlayerName = "Guest", Score = 1, TotalQuestions = 5, TakenAt = DateTime.Now.AddHours(-2) },
        },
    };

    db.Quizzes.AddRange(science, history, football);
    db.SaveChanges();
}
