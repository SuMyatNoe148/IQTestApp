-- ============================================================
-- IQTestApp Database Setup Script
-- Run against: .\SQLEXPRESS
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'QuizzDb')
BEGIN
    CREATE DATABASE QuizzDb;
END
GO

USE QuizzDb;
GO

-- ── Users ─────────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE Users (
        Id       INT IDENTITY(1,1) PRIMARY KEY,
        Name     NVARCHAR(100)  NOT NULL,
        Email    NVARCHAR(200)  NOT NULL UNIQUE,
        Password NVARCHAR(500)  NOT NULL,
        Age      INT            NULL
    );
END
GO

-- ── Migration: ensure Age column exists on older databases ─
IF NOT EXISTS (SELECT * FROM sys.columns WHERE Name = 'Age' AND Object_ID = Object_ID('Users'))
BEGIN
    ALTER TABLE Users ADD Age INT NULL;
END
GO

-- ── Results ───────────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Results')
BEGIN
    CREATE TABLE Results (
        Id        INT IDENTITY(1,1) PRIMARY KEY,
        user_id   INT            NOT NULL REFERENCES Users(Id),
        score     INT            NOT NULL,
        grade     NVARCHAR(2)    NOT NULL,
        date_time DATETIME       NOT NULL DEFAULT GETDATE()
    );
END
GO

-- ── Questions ─────────────────────────────────────────────
-- Columns: Id, Text, Type, Options, CorrectAnswer
-- Type values: 'MCQ', 'TF', 'FQ'
-- Options: pipe-separated for MCQ e.g. "A|B|C|D", NULL for others
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Questions')
BEGIN
    CREATE TABLE Questions (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        Text          NVARCHAR(1000) NOT NULL,
        Type          NVARCHAR(10)   NOT NULL,
        Options       NVARCHAR(1000) NULL,
        CorrectAnswer NVARCHAR(500)  NOT NULL
    );
END
GO

-- ── Seed Questions (only if empty) ────────────────────────
IF NOT EXISTS (SELECT TOP 1 1 FROM Questions)
BEGIN
    -- MCQ: Multiple Choice Questions
    INSERT INTO Questions (Text, Type, Options, CorrectAnswer) VALUES
    ('What is 15 + 27?',                                              'MCQ', '40|42|43|45',                           '42'),
    ('Which number comes next: 2, 4, 8, 16, __?',                    'MCQ', '24|30|32|36',                           '32'),
    ('A train travels 60 km/h. How far in 2.5 hours?',               'MCQ', '120 km|140 km|150 km|160 km',           '150 km'),
    ('Which shape has exactly 6 sides?',                              'MCQ', 'Pentagon|Hexagon|Heptagon|Octagon',     'Hexagon'),
    ('Find the odd one out: 3, 5, 7, 9, 11',                        'MCQ', '3|9|11|None',                           '9'),
    ('If ALL cats are animals and SOME animals are black, then:',     'MCQ', 'All cats are black|Some cats may be black|No cats are black|Cannot determine', 'Some cats may be black'),
    ('What is 12 × 12?',                                             'MCQ', '124|134|144|154',                       '144'),
    ('Which is the largest prime number under 20?',                   'MCQ', '17|18|19|16',                           '19'),
    ('Solve: 5x + 10 = 35',                                          'MCQ', 'x=3|x=4|x=5|x=6',                      'x=5'),
    ('A rectangle has length 8 and width 5. What is the area?',      'MCQ', '30|35|40|45',                           '40'),
    ('Which word is the antonym of "Benevolent"?',                   'MCQ', 'Kind|Generous|Malevolent|Caring',       'Malevolent'),
    ('Complete the analogy: Book is to Library as Painting is to ?', 'MCQ', 'Artist|Canvas|Museum|Gallery',          'Museum'),
    ('What is 20% of 250?',                                          'MCQ', '40|45|50|55',                           '50'),
    ('Which number does not belong: 4, 9, 16, 20, 25?',             'MCQ', '4|9|20|25',                             '20'),
    ('If a = 3, b = 4, what is √(a² + b²)?',                        'MCQ', '4|5|6|7',                               '5'),
    ('What fraction is 3 out of 12?',                                'MCQ', '1/3|1/4|1/5|1/6',                      '1/4'),
    ('How many degrees in a right angle?',                           'MCQ', '45|60|90|180',                          '90'),
    ('Which pattern comes next: O X O X O __?',                      'MCQ', 'O|X|OX|XO',                            'X'),
    ('What is 7 cubed (7³)?',                                        'MCQ', '343|363|373|383',                       '343'),
    ('A clock shows 3:15. What is the angle between hands?',         'MCQ', '0°|7.5°|15°|30°',                     '7.5°'),

    -- True/False Questions
    ('The square root of 144 is 12.',                                'TF', NULL, 'True'),
    ('A hexagon has 8 sides.',                                       'TF', NULL, 'False'),
    ('16 is a perfect square.',                                      'TF', NULL, 'True'),
    ('All squares are rectangles.',                                  'TF', NULL, 'True'),
    ('The sum of angles in a triangle is 180 degrees.',             'TF', NULL, 'True'),
    ('7 is an even number.',                                         'TF', NULL, 'False'),
    ('The next prime after 13 is 17.',                              'TF', NULL, 'True'),
    ('50% of 80 is 40.',                                             'TF', NULL, 'True'),
    ('A right angle measures 100 degrees.',                         'TF', NULL, 'False'),
    ('The product of two negative numbers is positive.',            'TF', NULL, 'True'),

    -- Free-text / Short Answer
    ('What is the capital of France?',                              'FQ', NULL, 'Paris'),
    ('How many sides does a triangle have?',                        'FQ', NULL, '3'),
    ('What is 8 × 7?',                                              'FQ', NULL, '56'),
    ('What color do you get by mixing red and blue?',               'FQ', NULL, 'Purple'),
    ('What is the square root of 81?',                              'FQ', NULL, '9'),
    ('How many seconds are in one minute?',                         'FQ', NULL, '60'),
    ('What is 100 divided by 4?',                                   'FQ', NULL, '25'),
    ('Name the planet closest to the Sun.',                         'FQ', NULL, 'Mercury'),
    ('What is 2 to the power of 10?',                               'FQ', NULL, '1024'),
    ('How many letters are in the English alphabet?',               'FQ', NULL, '26');
END
GO

PRINT 'QuizzDb setup complete.';
GO
