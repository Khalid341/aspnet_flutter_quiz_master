class QuizSummary {
  final int id;
  final String title;
  final String description;
  final String category;
  final String emoji;
  final String difficulty;
  final int questionCount;
  final int playsCount;

  QuizSummary({
    required this.id,
    required this.title,
    required this.description,
    required this.category,
    required this.emoji,
    required this.difficulty,
    required this.questionCount,
    required this.playsCount,
  });

  factory QuizSummary.fromJson(Map<String, dynamic> json) {
    return QuizSummary(
      id: json['id'] as int,
      title: json['title'] as String,
      description: json['description'] as String? ?? '',
      category: json['category'] as String? ?? '',
      emoji: json['emoji'] as String? ?? '',
      difficulty: json['difficulty'] as String? ?? 'Medium',
      questionCount: json['questionCount'] as int? ?? 0,
      playsCount: json['playsCount'] as int? ?? 0,
    );
  }
}
