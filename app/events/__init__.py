from flask import Blueprint

bp = Blueprint("events", __name__)

def check_date_passed(date: str) -> bool:
    """Checks if a date is in the future of passed

    Args:
        date (str): the date to be checked 

    Returns:
        bool: True is the date is in the passed. 
    """

    # TODO date logic 
    return True

from app.events import routes
