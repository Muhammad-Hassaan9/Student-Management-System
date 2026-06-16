-- Query For Creating Table

CREATE TABLE Students
(
    studentId INT PRIMARY KEY IDENTITY(1,1),

    fullName VARCHAR(100) NOT NULL,

    registrationNumber VARCHAR(50) UNIQUE NOT NULL,

    gender VARCHAR(10) NOT NULL,

    email VARCHAR(100),

    phoneNumber VARCHAR(20),

    address VARCHAR(200),

    class VARCHAR(50),

    semester VARCHAR(20)
);

-- Query For Inserting Sample Record

INSERT INTO Students
(
    fullName,
    registrationNumber,
    gender,
    email,
    phoneNumber,
    address,
    class,
    semester
)
VALUES
(
    'Hassaan',
    '2026-BSSE-1',
    'Male',
    'hassaan@gmail.com',
    '03001234567',
    'Lahore',
    'BSSE',
    '1'
);