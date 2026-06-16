-- Query For Creating Table

CREATE TABLE StudentMarks
(
    marksId INT PRIMARY KEY IDENTITY(1,1),

    registrationNumber VARCHAR(50) UNIQUE NOT NULL,

    studentName VARCHAR(100) NOT NULL,

    class VARCHAR(50) NOT NULL,

    semester VARCHAR(20) NOT NULL,

    subjectName1 VARCHAR(50),
    obtainedMarks1 INT,
    totalMarks1 INT,

    subjectName2 VARCHAR(50),
    obtainedMarks2 INT,
    totalMarks2 INT,

    subjectName3 VARCHAR(50),
    obtainedMarks3 INT,
    totalMarks3 INT,

    subjectName4 VARCHAR(50),
    obtainedMarks4 INT,
    totalMarks4 INT,

    subjectName5 VARCHAR(50),
    obtainedMarks5 INT,
    totalMarks5 INT,

    grandObtainedMarks INT,

    grandTotalMarks INT,

    percentage DECIMAL(5,2),

    grade VARCHAR(5),

    remarks VARCHAR(20)
);

-- Query For Inserting Sample Record

INSERT INTO StudentMarks
(
    registrationNumber,
    studentName,
    class,
    semester,

    subjectName1,
    obtainedMarks1,
    totalMarks1,

    subjectName2,
    obtainedMarks2,
    totalMarks2,

    subjectName3,
    obtainedMarks3,
    totalMarks3,

    subjectName4,
    obtainedMarks4,
    totalMarks4,

    subjectName5,
    obtainedMarks5,
    totalMarks5,

    grandObtainedMarks,
    grandTotalMarks,

    percentage,
    grade,
    remarks
)
VALUES
(
    '2026-BSSE-1',
    'Hassaan',
    'BSSE',
    '1',

    'Programming Fundamentals',
    85,
    100,

    'Mathematics',
    90,
    100,

    'Physics',
    80,
    100,

    'English',
    75,
    100,

    'ICT',
    88,
    100,

    418,
    500,

    83.60,
    'A',
    'Pass'
);