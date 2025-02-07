from app.db import db
from enum import Enum

class Leerroute(Enum):
    BIM = "Business IT en Management"
    SE = "Software Enginering"
    GD = "Game Development"
    TI = "Technische Informatica"
    CS = "Cyber Security"


class Teacher(db.Model):
    name = db.Column(db.String(50), primary_key=True)
    leerroute = db.Column(db.Enum(Leerroute))
    events = db.relationship("LearnEvent", backref="events")

    def __repr__(self):
        return f"<Teacher {self.name} van {self.leerroute}>"