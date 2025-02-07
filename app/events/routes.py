from dateutil.parser import isoparse
from flask import redirect, render_template, request, url_for

from app.events import bp
from app.db import db
from app.events.models import LearnEvent


@bp.route("/")
def index():
    """returns the events index page"""
    events = LearnEvent.query.all()
    return render_template("events/index.html", events=events)


@bp.route("/view/<int:event_id>")
def view(event_id):
    event = LearnEvent.query.get_or_404(event_id)
    return render_template("events/view.html", event=event)


@bp.route("/create", methods=["GET", "POST"])
def create():
    if request.method == "POST":

        description = request.form["description"]
        date = request.form["date"]
        event = LearnEvent(description=description, date=date)

        # TODO: Add teacher to event
        # TODO: Add period to event

        db.session.add(event)
        db.session.commit()

        return redirect(url_for("events.view", event_id=event.id))

    return render_template("events/edit.html")


@bp.route("/edit/<int:event_id>", methods=["GET", "POST"])
def edit(event_id):
    event = LearnEvent.query.get_or_404(event_id)

    if request.method == "POST":

        description = request.form["description"]
        date = request.form["date"]

        event.description = description
        event.date = date
        
        # TODO: Add teacher to event
        # TODO: Add period to event

        db.session.add(event)
        db.session.commit()

        return redirect(url_for("events.view", event_id=event.id))

    return render_template("events/edit.html", event=event)


@bp.post("/delete/<int:event_id>")
def delete(event_id):
    event = LearnEvent.query.get_or_404(event_id)
    db.session.delete(event)
    db.session.commit()
    return redirect(url_for("events.index"))
