```plantuml
@startuml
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
    +DateTime CreatedAt
}

class Score {
    +int Id
    +int Value
    +DateTime TimeOfPlay
    +int PlayerId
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
    +int QuestionId
    +int CorrectAnswerId
    +int IncorrectAnswerId
    +DateTime CreatedAt
}

' ========== DTO CLASSES ==========

class PlayerDto {
    +string Name
}

class ScoreDto {
    +int Value
    +int PlayerId
}

class QuestionAnswerDto {
    +string Text
    +string CorrectAnswer
    +string IncorrectAnswer
}

' ========== CONTROLLERS ==========

class PlayersController {
    -PlayerService _playerService
    +GetPlayer(int id)
    +CreatePlayer(PlayerDto dto)
    +UpdatePlayer(int id, PlayerDto dto)
    +DeletePlayer(int id)
}

class ScoresController {
    -ScoreService _scoreService
    +GetScore(int id)
    +CreateScore(ScoreDto dto)
    +GetScoresForPlayer(int playerId)
}

class QuestionsController {
    -QuestionService _questionService
    +GetQuestionAnswer(int id)
    +CreateQuestionAnswer(QuestionAnswerDto dto)
    +GetAllQuestionAnswers()
}

' ========== SERVICES ==========

class PlayerService {
    +GetPlayerById(int id)
    +CreatePlayer(PlayerDto dto)
    +UpdatePlayer(int id, PlayerDto dto)
    +DeletePlayer(int id)
}

class ScoreService {
    +GetScoreById(int id)
    +CreateScore(ScoreDto dto)
    +GetScoresForPlayer(int playerId)
}

class QuestionService {
    +GetQuestionAnswerById(int id)
    +CreateQuestionAnswers(QuestionAnswerDto dto)
    +GetAllQuestionAnswers()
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

GameDbContext --> Player 
GameDbContext --> Score
GameDbContext --> Question
GameDbContext --> Answer
GameDbContext --> QuestionAnswer

BaseService --> GameDbContext 

QuestionAnswer --> Answer
QuestionAnswer --> Answer
QuestionAnswer --> Question

PlayersController --> PlayerService
ScoresController --> ScoreService 
QuestionsController --> QuestionService 

' DTO relationships
PlayersController --> PlayerDto
ScoresController --> ScoreDto
QuestionsController --> QuestionAnswerDto

PlayerService --> PlayerDto
ScoreService --> ScoreDto
QuestionService --> QuestionAnswerDto

QuestionAnswerDto --> Question
QuestionAnswerDto --> Answer
QuestionService --> QuestionAnswer
QuestionService --> Answer
@enduml
```