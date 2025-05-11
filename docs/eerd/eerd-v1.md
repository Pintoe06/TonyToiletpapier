```plantuml
@startuml
!define table(x) entity x
!define primaryKey(x) <b>x</b>

' ========== ENTITIES ==========

table(Player) {
  primaryKey(Id): int
  Name: string
  Email: string
  CreatedAt: datetime
}

table(Score) {
  primaryKey(Id): int
  Value: int
  TimeOfPlay: datetime
  PlayerId: int <<FK>>
  CreatedAt: datetime
}

table(Question) {
  primaryKey(Id): int
  Text: string
  CreatedAt: datetime
}

table(Answer) {
  primaryKey(Id): int
  AnswerText: string
  CreatedAt: datetime
}

table(QuestionAnswer) {
  QuestionId: int <<FK>>
  CorrectAnswerId: int <<FK>>
  IncorrectAnswerId: int <<FK>>
  primaryKey(QuestionId)
}

' ========== RELATIONSHIPS ==========

Player ||--o{ Score : has
Question ||--o{ QuestionAnswer : has
Answer ||--o{ QuestionAnswer : correct answer
Answer ||--o{ QuestionAnswer : incorrect answer
@enduml
```