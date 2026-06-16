-- Query For Creating Table

CREATE TABLE StudentFees
(
    feeId INT PRIMARY KEY IDENTITY(1,1),

    registrationNumber VARCHAR(50) UNIQUE NOT NULL,

    studentName VARCHAR(100) NOT NULL,

    class VARCHAR(50) NOT NULL,

    semester VARCHAR(20) NOT NULL,

    tuitionFees DECIMAL(10,2),

    labFees DECIMAL(10,2),

    libraryFees DECIMAL(10,2),

    transportFees DECIMAL(10,2),

    otherFees DECIMAL(10,2),

    subtotalFees DECIMAL(10,2),

    discountPercent DECIMAL(5,2),

    discountAmount DECIMAL(10,2),

    totalFees DECIMAL(10,2),

    taxPercent DECIMAL(5,2),

    taxAmount DECIMAL(10,2),

    grandTotal DECIMAL(10,2)
);

-- Query For Inserting Sample Record

INSERT INTO StudentFees
(
    registrationNumber,
    studentName,
    class,
    semester,
    tuitionFees,
    labFees,
    libraryFees,
    transportFees,
    otherFees,
    subtotalFees,
    discountPercent,
    discountAmount,
    totalFees,
    taxPercent,
    taxAmount,
    grandTotal
)
VALUES
(
    '2026-BSSE-1',
    'Hassaan',
    'BSSE',
    '1',
    50000,
    5000,
    2000,
    3000,
    1000,
    61000,
    10,
    6100,
    54900,
    5,
    2745,
    57645
);