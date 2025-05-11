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
    +string Name
    +string Email
}

class Score {
    +int Value
    +DateTime TimeOfPlay
    +int PlayerId
}

class Question {
    +string Text
    +string CorrectAnswer
}

class Answer {
    +string AnswerText
    +int PlayerId
    +int QuestionId
}

' ========== CONTROLLERS ==========

class PlayersController {
    +GetPlayer(int id)
    +CreatePlayer(Player player)
    +UpdatePlayer(int id, Player player)
    +DeletePlayer(int id)
}

class ScoresController {
    +GetScore(int id)
    +CreateScore(Score score)
    +GetScoresForPlayer(int playerId)
}

class QuestionsController {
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

@enduml
```