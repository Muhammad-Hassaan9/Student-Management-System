-- Query For Creating Table

CREATE TABLE Users
(
    userId INT PRIMARY KEY IDENTITY(1,1),

    fullName VARCHAR(100) NOT NULL,

    username VARCHAR(50) UNIQUE NOT NULL,

    gender VARCHAR(10) NOT NULL,

    email VARCHAR(100) UNIQUE NOT NULL,

    password VARCHAR(100) NOT NULL
);

-- Query For Inserting Sample Record

INSERT INTO Users
(
    fullName,
    username,
    gender,
    email,
    password
)
VALUES
(
    'Muhammad Hassaan',
    'hassaan',
    'Male',
    'hassaan@gmail.com',
    '12345'
);