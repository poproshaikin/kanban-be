BEGIN;

CREATE TABLE users(
    id SERIAL PRIMARY KEY,
    username VARCHAR(255) NOT NULL,
    email VARCHAR(255) NOT NULL
);

CREATE TABLE columns(
    id SERIAL PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    user_id INTEGER NOT NULL,
    
    FOREIGN KEY (user_id) REFERENCES users(id)
);

CREATE TABLE items(
    id SERIAL PRIMARY KEY, 
    column_id SERIAL NOT NULL,
    name VARCHAR(255) NOT NULL,
    is_done BOOLEAN NOT NULL DEFAULT(false),
    description TEXT NOT NULL DEFAULT(''),
    
    FOREIGN KEY (column_id) REFERENCES columns(id)
);

COMMIT;