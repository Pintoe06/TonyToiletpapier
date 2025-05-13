```plantuml
@startuml
' Hide icons and simplify layout
skinparam classAttributeIconSize 0
skinparam linetype ortho

' ========== BASE CLASSES ==========

abstract class BaseEntity {
    +int Id
    +DateTime CreatedAt
}

abstract class BaseService {
    +GameDbContext _context
}

abstract class BaseController {
    +ILogger Logger
}

' ========== ENTITY CLASSES ==========

class Player {
    +int Id
    +string Name
    +string Email
    +DateTime CreatedAt
}

class Score {
    +int Id
    +int Value
    +DateTime TimeOfPlay
    +int PlayerId  ' Foreign Key for Player
    +DateTime CreatedAt
}

class Question {
    +int Id
    +string Text
    +string CorrectAnswer
    +DateTime CreatedAt
}

class Answer {
    +int Id
    +string AnswerText
    +DateTime CreatedAt
}

class QuestionAnswer {
    +int QuestionId  ' Foreign Key for Question
    +int CorrectAnswerId  ' Foreign Key for Answer (Correct)
    +int IncorrectAnswerId  ' Foreign Key for Answer (Incorrect)
    +DateTime CreatedAt
}

' ========== CONTROLLERS ==========

class PlayersController {
    -PlayerService _playerService
    +GetPlayer(int id)
    +CreatePlayer(Player player)
    +UpdatePlayer(int id, Player player)
    +DeletePlayer(int id)
}

class ScoresController {
    -ScoreService _scoreService
    +GetScore(int id)
    +CreateScore(Score score)
    +GetScoresForPlayer(int playerId)
}

class QuestionsController {
    -QuestionService _questionService
    +GetQuestion(int id)
    +CreateQuestion(Question question)
    +GetAllQuestions()
}

' ========== SERVICES ==========

class PlayerService {
    +GetPlayerById(int id)
    +CreatePlayer(Player player)
    +UpdatePlayer(int id, Player player)
    +DeletePlayer(int id)
}

class ScoreService {
    +GetScoreById(int id)
    +CreateScore(Score score)
    +GetScoresForPlayer(int playerId)
}

class QuestionService {
    +GetQuestionById(int id)
    +CreateQuestion(Question question)
    +GetAllQuestions()
}

class GameDbContext {
    +DbSet<Player> Players
    +DbSet<Score> Scores
    +DbSet<Question> Questions
    +DbSet<Answer> Answers
    +DbSet<QuestionAnswer> QuestionAnswers
}

' ========== INHERITANCE ==========

Player --|> BaseEntity
Score --|> BaseEntity
Question --|> BaseEntity
Answer --|> BaseEntity

PlayerService --|> BaseService
ScoreService --|> BaseService
QuestionService --|> BaseService

PlayersController --|> BaseController
ScoresController --|> BaseController
QuestionsController --|> BaseController

' ========== RELATIONSHIPS ==========

' Association of DbSet in GameDbContext
GameDbContext --> Player 
GameDbContext --> Score
GameDbContext --> Question
GameDbContext --> Answer
GameDbContext --> QuestionAnswer

' BaseService uses GameDbContext
BaseService --> GameDbContext 

' Relating QuestionAnswer with Answer and Question
QuestionAnswer --> Answer
QuestionAnswer --> Answer
QuestionAnswer --> Question

' Controllers using services
PlayersController --> PlayerService
ScoresController --> ScoreService 
QuestionsController --> QuestionService 

@enduml
```