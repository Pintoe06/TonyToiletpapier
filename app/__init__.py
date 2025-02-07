"""Entry point for Flask application"""

from flask import Flask, render_template
from flask_migrate import Migrate

from app.cli import init_db, reset_db
from app.events import bp as events_bp
from app.teachers import bp as teachers_bp 
from app.main import bp as main_bp
from app.db import db


def create_app():
    app = Flask(__name__)

    app.config.from_pyfile("settings.py")

    app.register_blueprint(main_bp)

    app.register_blueprint(events_bp, url_prefix="/events")
    app.register_blueprint(teachers_bp, url_prefix="/teachers")

    db.init_app(app)
    migrate = Migrate(app, db)

    app.cli.add_command(init_db)
    app.cli.add_command(reset_db)

    # Error handling for the 404 page not found in the app
    @app.errorhandler(404)
    def not_found(e):
        return render_template("404.html", e=e)

    return app
