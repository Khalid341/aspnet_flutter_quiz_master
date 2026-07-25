class SubmitResult {
  final int score;
  final int totalQuestions;
  final double percentage;
  final List<CorrectAnswer> correctAnswerIds;
  final List<LeaderboardEntry> leaderboard;

  SubmitResult({
    required this.score,
    required this.totalQuestions,
    required this.percentage,
    required this.correctAnswerIds,
    required this.leaderboard,
  });

  factory SubmitResult.fromJson(Map<String, dynamic> json) {
    return SubmitResult(
      score: json['score'] as int,
      totalQuestions: json['totalQuestions'] as int,
      percentage: (json['percentage'] as num).toDouble(),
      correctAnswerIds: (json['correctAnswerIds'] as List)
          .map((e) => CorrectAnswer.fromJson(e as Map<String, dynamic>))
          .toList(),
      leaderboard: (json['leaderboard'] as List)
          .map((e) => LeaderboardEntry.fromJson(e as Map<String, dynamic>))
          .toList(),
    );
  }
}

class CorrectAnswer {
  final int questionId;
  final int answerId;

  CorrectAnswer({required this.questionId, required this.answerId});

  factory CorrectAnswer.fromJson(Map<String, dynamic> json) {
    return CorrectAnswer(
      questionId: json['questionId'] as int,
      answerId: json['answerId'] as int,
    );
  }
}

class LeaderboardEntry {
  final int id;
  final String playerName;
  final int score;
  final int totalQuestions;
  final DateTime takenAt;

  LeaderboardEntry({
    required this.id,
    required this.playerName,
    required this.score,
    required this.totalQuestions,
    required this.takenAt,
  });

  factory LeaderboardEntry.fromJson(Map<String, dynamic> json) {
    return LeaderboardEntry(
      id: json['id'] as int,
      playerName: json['playerName'] as String,
      score: json['score'] as int,
      totalQuestions: json['totalQuestions'] as int,
      takenAt: DateTime.parse(json['takenAt'] as String),
    );
  }
}
