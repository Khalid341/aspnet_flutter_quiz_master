import 'package:flutter/material.dart';
import '../models/play_quiz.dart';
import '../models/result.dart';
import 'quizzes_screen.dart';

class ResultScreen extends StatelessWidget {
  final SubmitResult result;
  final PlayQuiz quiz;
  final Map<int, int> answers;
  final String playerName;

  const ResultScreen({
    super.key,
    required this.result,
    required this.quiz,
    required this.answers,
    required this.playerName,
  });

  String _feedbackEmoji() {
    if (result.percentage >= 80) return '🏆';
    if (result.percentage >= 50) return '👍';
    return '💪';
  }

  String _feedbackText() {
    if (result.percentage >= 80) return 'Excellent!';
    if (result.percentage >= 50) return 'Good job!';
    return 'Keep trying!';
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('Results'),
        automaticallyImplyLeading: false,
      ),
      body: SingleChildScrollView(
        padding: const EdgeInsets.all(24),
        child: Column(
          children: [
            Text(_feedbackEmoji(), style: const TextStyle(fontSize: 64)),
            const SizedBox(height: 8),
            Text(
              _feedbackText(),
              style: Theme.of(context).textTheme.headlineMedium,
            ),
            const SizedBox(height: 16),
            Text(
              '${result.score} / ${result.totalQuestions}',
              style: Theme.of(context).textTheme.displaySmall?.copyWith(
                    fontWeight: FontWeight.bold,
                  ),
            ),
            Text(
              '${result.percentage.toStringAsFixed(1)}%',
              style: Theme.of(context).textTheme.titleLarge?.copyWith(
                    color: Theme.of(context).colorScheme.primary,
                  ),
            ),
            const SizedBox(height: 32),

            // Leaderboard
            Card(
              child: Padding(
                padding: const EdgeInsets.all(16),
                child: Column(
                  crossAxisAlignment: CrossAxisAlignment.start,
                  children: [
                    Text(
                      'Leaderboard',
                      style: Theme.of(context).textTheme.titleLarge,
                    ),
                    const SizedBox(height: 12),
                    if (result.leaderboard.isEmpty)
                      const Text('No leaderboard entries yet.')
                    else
                      Table(
                        columnWidths: const {
                          0: FlexColumnWidth(1),
                          1: FlexColumnWidth(3),
                          2: FlexColumnWidth(2),
                        },
                        children: [
                          TableRow(
                            children: [
                              Padding(
                                padding: const EdgeInsets.only(bottom: 8),
                                child: Text('#',
                                    style: TextStyle(
                                        fontWeight: FontWeight.bold,
                                        color: Theme.of(context)
                                            .colorScheme
                                            .outline)),
                              ),
                              Padding(
                                padding: const EdgeInsets.only(bottom: 8),
                                child: Text('Player',
                                    style: TextStyle(
                                        fontWeight: FontWeight.bold,
                                        color: Theme.of(context)
                                            .colorScheme
                                            .outline)),
                              ),
                              Padding(
                                padding: const EdgeInsets.only(bottom: 8),
                                child: Text('Score',
                                    style: TextStyle(
                                        fontWeight: FontWeight.bold,
                                        color: Theme.of(context)
                                            .colorScheme
                                            .outline)),
                              ),
                            ],
                          ),
                          ...result.leaderboard.asMap().entries.map((entry) {
                            final rank = entry.key + 1;
                            final e = entry.value;
                            final isCurrentPlayer =
                                e.playerName == playerName;
                            return TableRow(
                              children: [
                                Padding(
                                  padding: const EdgeInsets.symmetric(vertical: 6),
                                  child: Text('$rank'),
                                ),
                                Padding(
                                  padding: const EdgeInsets.symmetric(vertical: 6),
                                  child: Text(
                                    e.playerName,
                                    style: TextStyle(
                                      fontWeight: isCurrentPlayer
                                          ? FontWeight.bold
                                          : FontWeight.normal,
                                      color: isCurrentPlayer
                                          ? Theme.of(context).colorScheme.primary
                                          : null,
                                    ),
                                  ),
                                ),
                                Padding(
                                  padding: const EdgeInsets.symmetric(vertical: 6),
                                  child: Text('${e.score}/${e.totalQuestions}'),
                                ),
                              ],
                            );
                          }),
                        ],
                      ),
                  ],
                ),
              ),
            ),
            const SizedBox(height: 24),

            // Review answers button
            SizedBox(
              width: double.infinity,
              child: OutlinedButton.icon(
                onPressed: () {
                  Navigator.push(
                    context,
                    MaterialPageRoute(
                      builder: (_) => _ReviewScreen(
                        quiz: quiz,
                        answers: answers,
                        correctAnswerIds: result.correctAnswerIds,
                      ),
                    ),
                  );
                },
                icon: const Icon(Icons.rate_review),
                label: const Text('Review Answers'),
              ),
            ),
            const SizedBox(height: 12),

            // Back to quizzes button
            SizedBox(
              width: double.infinity,
              child: ElevatedButton(
                onPressed: () {
                  Navigator.pushAndRemoveUntil(
                    context,
                    MaterialPageRoute(builder: (_) => const QuizzesScreen()),
                    (route) => false,
                  );
                },
                child: const Text('Back to Quizzes'),
              ),
            ),
          ],
        ),
      ),
    );
  }
}

class _ReviewScreen extends StatelessWidget {
  final PlayQuiz quiz;
  final Map<int, int> answers;
  final List<CorrectAnswer> correctAnswerIds;

  const _ReviewScreen({
    required this.quiz,
    required this.answers,
    required this.correctAnswerIds,
  });

  int _correctAnswerForQuestion(int questionId) {
    final entry = correctAnswerIds.firstWhere(
      (e) => e.questionId == questionId,
      orElse: () => CorrectAnswer(questionId: 0, answerId: 0),
    );
    return entry.answerId;
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Review Answers')),
      body: ListView.builder(
        padding: const EdgeInsets.all(16),
        itemCount: quiz.questions.length,
        itemBuilder: (context, index) {
          final question = quiz.questions[index];
          final chosenAnswerId = answers[question.id];
          final correctId = _correctAnswerForQuestion(question.id);

          return Card(
            margin: const EdgeInsets.only(bottom: 16),
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    'Q${index + 1}: ${question.text}',
                    style: Theme.of(context).textTheme.titleMedium,
                  ),
                  const SizedBox(height: 12),
                  ...question.answers.map((answer) {
                    final isChosen = answer.id == chosenAnswerId;
                    final isCorrect = answer.id == correctId;

                    Color? bgColor;
                    IconData? icon;

                    if (isCorrect) {
                      bgColor = Colors.green.withValues(alpha: 0.15);
                      icon = Icons.check_circle;
                    } else if (isChosen && !isCorrect) {
                      bgColor = Colors.red.withValues(alpha: 0.15);
                      icon = Icons.cancel;
                    }

                    return Container(
                      margin: const EdgeInsets.only(bottom: 8),
                      padding: const EdgeInsets.all(12),
                      decoration: BoxDecoration(
                        color: bgColor,
                        border: Border.all(
                          color: isCorrect
                              ? Colors.green
                              : (isChosen ? Colors.red : Colors.grey.shade300),
                          width: isCorrect || isChosen ? 2 : 1,
                        ),
                        borderRadius: BorderRadius.circular(8),
                      ),
                      child: Row(
                        children: [
                          if (icon != null) ...[
                            Icon(icon,
                                color: isCorrect ? Colors.green : Colors.red,
                                size: 20),
                            const SizedBox(width: 8),
                          ],
                          Expanded(child: Text(answer.text)),
                          if (isChosen && !isCorrect)
                            const Text('Your pick',
                                style: TextStyle(
                                    fontSize: 12, color: Colors.red)),
                          if (isCorrect)
                            const Text('Correct',
                                style: TextStyle(
                                    fontSize: 12,
                                    color: Colors.green,
                                    fontWeight: FontWeight.bold)),
                        ],
                      ),
                    );
                  }),
                ],
              ),
            ),
          );
        },
      ),
    );
  }
}
