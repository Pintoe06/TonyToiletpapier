from sqlalchemy import func
from app.db import db

class LearnEvent(db.Model):
    id = db.Column(db.Integer, primary_key=True)
    description = db.Column(db.String(100), nullable=False)
    date = db.Column(db.DateTime)
    period = db.Column(db.Interval)
    creation_date = db.Column(db.DateTime, nullable=False, server_default=func.now())
    teacher = db.Column(db.String(50), db.ForeignKey("teacher.name"))

    def __repr__(self):
        return f"<Event {self.description} op {self.date} voor {self.period}>"

# Create a many-to-many relationship between Studio and Profile
studio_profile = db.Table(
    "studio_profile",
    db.Column("studio_id", db.Integer, db.ForeignKey("studio.id")),
    db.Column("profile_id", db.Integer, db.ForeignKey("profile.id")),
)

class Studio(db.Model):
    id = db.Column(db.Integer, primary_key=True)
    title = db.Column(db.String(100), nullable=False)
    profiles = db.relationship("Profile", secondary=studio_profile, backref="profiles") # many-to-many

class Profile(db.Model):
    id = db.Column(db.Integer, primary_key=True)
    title = db.Column(db.String(100), nullable=False)
