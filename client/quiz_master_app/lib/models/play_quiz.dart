class PlayQuiz {
  final int id;
  final String title;
  final String description;
  final String category;
  final String emoji;
  final String difficulty;
  final List<PlayQuestion> questions;

  PlayQuiz({
    required this.id,
    required this.title,
    required this.description,
    required this.category,
    required this.emoji,
    required this.difficulty,
    required this.questions,
  });

  factory PlayQuiz.fromJson(Map<String, dynamic> json) {
    return PlayQuiz(
      id: json['id'] as int,
      title: json['title'] as String,
      description: json['description'] as String? ?? '',
      category: json['category'] as String? ?? '',
      emoji: json['emoji'] as String? ?? '',
      difficulty: json['difficulty'] as String? ?? 'Medium',
      questions: (json['questions'] as List)
          .map((q) => PlayQuestion.fromJson(q as Map<String, dynamic>))
          .toList(),
    );
  }
}

class PlayQuestion {
  final int id;
  final String text;
  final List<PlayAnswer> answers;

  PlayQuestion({
    required this.id,
    required this.text,
    required this.answers,
  });

  factory PlayQuestion.fromJson(Map<String, dynamic> json) {
    return PlayQuestion(
      id: json['id'] as int,
      text: json['text'] as String,
      answers: (json['answers'] as List)
          .map((a) => PlayAnswer.fromJson(a as Map<String, dynamic>))
          .toList(),
    );
  }
}

class PlayAnswer {
  final int id;
  final String text;

  PlayAnswer({required this.id, required this.text});

  factory PlayAnswer.fromJson(Map<String, dynamic> json) {
    return PlayAnswer(
      id: json['id'] as int,
      text: json['text'] as String,
    );
  }
}
