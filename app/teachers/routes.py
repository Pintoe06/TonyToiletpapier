from flask import render_template

from app.teachers import bp
from app.teachers.models import Teacher

@bp.route("/")
def index():
    """returns the events index page"""
    teachers = Teacher.query.all()
    return render_template("teachers/index.html", teachers=teachers)

@bp.route("/view/<teacher_name>")
def view(teacher_name):
    """returns the events index page"""
    teacher = Teacher.query.get(teacher_name)
    return render_template("teachers/view.html", teacher=teacher)

# TODO: Implement the create route
@bp.route("/create")
def create():
    """returns the events index page"""
    return render_template("index.html")

# TODO: Implement the edit route with the corresponding html file
# ...

# TODO: Implement the delete route
# ...
