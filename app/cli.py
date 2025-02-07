from datetime import date, timedelta
from flask.cli import with_appcontext
from app.db import db
from app.events.models import LearnEvent, Studio, Profile
from app.teachers.models import Teacher, Leerroute
import click


@click.command("init-db")
@with_appcontext
def init_db():
    db.create_all()

    # Create teacher objects
    jorrit = Teacher(name="Jorrit", leerroute=Leerroute.BIM)
    robs = Teacher(name="Rob Strober", leerroute=Leerroute.BIM)
    sybe = Teacher(name="Sybe", leerroute="BIM")
    robk = Teacher(name="Rob Kiebert", leerroute=Leerroute.SE)
    maarten = Teacher(name="Maarten", leerroute=Leerroute.SE)

    # Events
    feedback = LearnEvent(
        description="Expert review Software",
        date="2025-06-01",
        period=timedelta(hours=1),
        teacher=robk.name,
    )
    les = LearnEvent(
        description="Les binair",
        date=date(year=2025, month=5, day=3),
        period=timedelta(hours=1),
        teacher="Maarten",
    )

    medium_stake = LearnEvent(
        description="Mediumstake 1",
        date="2025-02-05",
        period=timedelta(weeks=1),
        teacher=jorrit.name,
    )
    
    medium_stake = LearnEvent(
        description="Mediumstake 1",
        date="2025-02-05",
        period=timedelta(weeks=1),
        teacher=jorrit.name,
    )

    # Profiles
    ai = Profile(title="AI Engineer")
    fullstack = Profile(title="Full Stack Engineer")

    # Studio with many to many relationship
    res_ai = Studio(title="Responsible AI")
    res_ai.profiles.append(ai)
    res_ai.profiles.append(fullstack)

    app_dev = Studio(title="Mobile development")
    app_dev.profiles.append(fullstack)

    db.session.add_all(
        [
            jorrit,
            robs,
            robk,
            maarten,
            sybe,
            medium_stake,
            feedback,
            les,
            ai,
            app_dev,
            fullstack,
            res_ai,
        ]
    )
    db.session.commit()


@click.command("reset-db")
@with_appcontext
def reset_db():
    db.drop_all()
