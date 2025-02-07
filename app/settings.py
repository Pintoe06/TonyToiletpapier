from os import environ
from sqlalchemy import URL

SECRET_KEY = environ.get("SECRET_KEY")

SQLALCHEMY_DATABASE_URI = URL.create(
    "mysql+mysqlconnector",
    username=environ.get("DB_USER"),
    password=environ.get("DB_PASSWORD"),
    host=environ.get("DB_HOST"),
    port=environ.get("DB_PORT"),
    database=environ.get("DATABASE"),
)
