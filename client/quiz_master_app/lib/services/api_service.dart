import 'dart:convert';
import 'package:http/http.dart' as http;
import '../models/quiz.dart';
import '../models/play_quiz.dart';
import '../models/result.dart';

class ApiService {
  // For Android emulator use http://10.0.2.2:5005
  static const String baseUrl = 'http://localhost:5005';

  static Future<List<QuizSummary>> getQuizzes() async {
    final response = await http.get(Uri.parse('$baseUrl/api/quizzes'));
    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);
      return data.map((q) => QuizSummary.fromJson(q)).toList();
    }
    throw Exception('Failed to load quizzes');
  }

  static Future<PlayQuiz> getPlayQuiz(int id) async {
    final response = await http.get(Uri.parse('$baseUrl/api/quizzes/$id/play'));
    if (response.statusCode == 200) {
      return PlayQuiz.fromJson(jsonDecode(response.body));
    }
    throw Exception('Failed to load quiz');
  }

  static Future<SubmitResult> submitQuiz(
    int quizId,
    String playerName,
    Map<int, int> answers,
  ) async {
    final answerList =
        answers.entries.map((e) => {'questionId': e.key, 'answerId': e.value}).toList();
    final body = jsonEncode({
      'playerName': playerName,
      'answers': answerList,
    });

    final response = await http.post(
      Uri.parse('$baseUrl/api/quizzes/$quizId/submit'),
      headers: {'Content-Type': 'application/json'},
      body: body,
    );

    if (response.statusCode == 200) {
      return SubmitResult.fromJson(jsonDecode(response.body));
    }
    throw Exception('Failed to submit quiz');
  }

  static Future<List<LeaderboardEntry>> getLeaderboard(int quizId) async {
    final response =
        await http.get(Uri.parse('$baseUrl/api/quizzes/$quizId/leaderboard'));
    if (response.statusCode == 200) {
      final List<dynamic> data = jsonDecode(response.body);
      return data.map((e) => LeaderboardEntry.fromJson(e)).toList();
    }
    throw Exception('Failed to load leaderboard');
  }
}
