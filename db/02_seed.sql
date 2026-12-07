/*
  PixelMarket seed data. Wipes every table except ProductViews and reloads a known, fixed data set.

  The tests expect exactly this data, so treat it as read-only. If you change it, run
  "dotnet run --project src/PixelMarket.Database -- reseed" to put it back.
*/

SET NOCOUNT ON;

DELETE FROM dbo.Reviews;
DELETE FROM dbo.OrderItems;
DELETE FROM dbo.Orders;
DELETE FROM dbo.Customers;
DELETE FROM dbo.Products;
DELETE FROM dbo.Genres;
UPDATE dbo.Employees SET ManagerId = NULL;
DELETE FROM dbo.Employees;

DBCC CHECKIDENT ('dbo.Reviews',    RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.OrderItems', RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.Orders',     RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.Customers',  RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.Products',   RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.Genres',     RESEED, 0) WITH NO_INFOMSGS;
DBCC CHECKIDENT ('dbo.Employees',  RESEED, 0) WITH NO_INFOMSGS;
GO

------------------------------------------------------------------------------------------------
-- Genres (Horror has no products yet)
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Genres ON;
INSERT INTO dbo.Genres (GenreId, Name) VALUES
    (1, N'Action'),
    (2, N'Puzzle'),
    (3, N'RPG'),
    (4, N'Strategy'),
    (5, N'Simulation'),
    (6, N'Horror');
SET IDENTITY_INSERT dbo.Genres OFF;

------------------------------------------------------------------------------------------------
-- Products
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Products ON;
INSERT INTO dbo.Products (ProductId, Name, GenreId, Price, ReleaseDate, StockQuantity, IsDiscontinued) VALUES
    ( 1, N'Neon Drifters',        1, 29.99, '2023-03-14',  40, 0),
    ( 2, N'Iron Vanguard',        1, 59.99, '2024-09-20',  25, 0),
    ( 3, N'Shadow Courier',       1, 19.99, '2022-11-02',  60, 0),
    ( 4, N'Blitz Brigade',        1,  9.99, '2021-05-18',   0, 1),
    ( 5, N'Sky Rampart',          1, 39.99, '2025-02-07',  30, 0),
    ( 6, N'Gearbox Garden',       2, 14.99, '2023-07-01',  80, 0),
    ( 7, N'Prism Paths',          2,  7.99, '2022-02-14', 120, 0),
    ( 8, N'The Quiet Lattice',    2, 19.99, '2024-04-22',  45, 0),
    ( 9, N'Tile Tactician',       2,  4.99, '2020-08-30',   0, 1),
    (10, N'Ember Crown',          3, 49.99, '2024-11-08',  35, 0),
    (11, N'Hollow Lanterns',      3, 34.99, '2023-10-27',  20, 0),
    (12, N'Saltwind Saga',        3, 24.99, '2022-06-09',  15, 0),
    (13, N'Starforge Chronicles', 3, 69.99, '2025-03-28',  50, 0),
    (14, N'Dominion of Dust',     4, 44.99, '2023-01-19',  22, 0),
    (15, N'Pocket Legions',       4, 12.99, '2024-06-05',  90, 0),
    (16, N'Harbor Lords',         4, 29.99, '2024-12-03',  18, 0),
    (17, N'Orchard Valley',       5, 19.99, '2023-05-11',  70, 0),
    (18, N'Transit Tycoon',       5, 24.99, '2024-02-29',  40, 0),
    (19, N'Deep Sea Lab',         5, 34.99, '2025-06-17',  28, 0),
    (20, N'Cozy Corner Cafe',     5, 14.99, '2024-08-08',  55, 0),
    (21, N'Rust & Rivet',         4, 22.99, '2023-09-14',  12, 0);
SET IDENTITY_INSERT dbo.Products OFF;

------------------------------------------------------------------------------------------------
-- Customers (13 and 14 have never ordered; 15 has only a cancelled order)
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Customers ON;
INSERT INTO dbo.Customers (CustomerId, FirstName, LastName, Email, Country, JoinedOn) VALUES
    ( 1, N'Ava',    N'Martinez', N'ava.martinez@example.com',   N'USA',     '2022-01-15'),
    ( 2, N'Liam',   N'O''Connor', N'liam.o''connor@example.com', N'Ireland', '2022-03-02'),
    ( 3, N'Sofia',  N'Rossi',    N'sofia.rossi@example.com',    N'Italy',   '2022-05-20'),
    ( 4, N'Noah',   N'Kim',      N'noah.kim@example.com',       N'USA',     '2022-07-04'),
    ( 5, N'Mia',    N'Schmidt',  N'mia.schmidt@example.com',    N'Germany', '2022-09-12'),
    ( 6, N'Ethan',  N'Brown',    N'ethan.brown@example.com',    N'Canada',  '2023-01-08'),
    ( 7, N'Olivia', N'Dubois',   N'olivia.dubois@example.com',  N'France',  '2023-02-25'),
    ( 8, N'Lucas',  N'Silva',    N'lucas.silva@example.com',    N'Brazil',  '2023-04-30'),
    ( 9, N'Chloe',  N'Nguyen',   N'chloe.nguyen@example.com',   N'USA',     '2023-08-14'),
    (10, N'James',  N'Wilson',   N'james.wilson@example.com',   N'UK',      '2023-11-03'),
    (11, N'Hana',   N'Sato',     N'hana.sato@example.com',      N'Japan',   '2024-01-21'),
    (12, N'Mateo',  N'Garcia',   N'mateo.garcia@example.com',   N'Spain',   '2024-03-09'),
    (13, N'Grace',  N'Lee',      N'grace.lee@example.com',      N'Canada',  '2024-06-18'),
    (14, N'Oscar',  N'Berg',     N'oscar.berg@example.com',     N'Sweden',  '2024-10-02'),
    (15, N'Zara',   N'Ahmed',    N'zara.ahmed@example.com',     N'UK',      '2025-01-27');
SET IDENTITY_INSERT dbo.Customers OFF;

------------------------------------------------------------------------------------------------
-- Orders
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Orders ON;
INSERT INTO dbo.Orders (OrderId, CustomerId, OrderDate, Status) VALUES
    ( 1,  1, '2024-01-05T09:15:00', N'Shipped'),
    ( 2,  2, '2024-01-19T14:02:00', N'Shipped'),
    ( 3,  3, '2024-02-03T11:47:00', N'Shipped'),
    ( 4,  1, '2024-02-27T20:31:00', N'Shipped'),
    ( 5,  4, '2024-03-12T08:05:00', N'Shipped'),
    ( 6,  5, '2024-03-30T16:44:00', N'Cancelled'),
    ( 7,  6, '2024-04-14T12:00:00', N'Shipped'),
    ( 8,  2, '2024-05-02T19:20:00', N'Shipped'),
    ( 9,  7, '2024-05-21T10:10:00', N'Shipped'),
    (10,  8, '2024-06-09T13:33:00', N'Shipped'),
    (11,  3, '2024-06-28T18:45:00', N'Shipped'),
    (12,  9, '2024-07-15T07:50:00', N'Shipped'),
    (13, 10, '2024-08-01T21:05:00', N'Shipped'),
    (14,  1, '2024-08-19T15:25:00', N'Shipped'),
    (15,  4, '2024-09-07T09:40:00', N'Shipped'),
    (16, 11, '2024-09-25T17:15:00', N'Shipped'),
    (17,  5, '2024-10-13T11:11:00', N'Shipped'),
    (18, 12, '2024-10-30T20:20:00', N'Shipped'),
    (19,  6, '2024-11-16T14:48:00', N'Cancelled'),
    (20,  9, '2024-12-04T10:30:00', N'Shipped'),
    (21,  2, '2024-12-21T22:05:00', N'Shipped'),
    (22,  7, '2025-01-09T08:30:00', N'Shipped'),
    (23,  8, '2025-01-26T13:13:00', N'Shipped'),
    (24, 15, '2025-02-11T16:00:00', N'Cancelled'),
    (25, 10, '2025-02-28T19:45:00', N'Shipped'),
    (26,  3, '2025-03-17T12:34:00', N'Shipped'),
    (27, 11, '2025-04-05T09:09:00', N'Shipped'),
    (28,  1, '2025-04-22T18:18:00', N'Shipped'),
    (29, 12, '2025-05-10T10:55:00', N'Shipped'),
    (30,  4, '2025-05-29T21:40:00', N'Shipped'),
    (31,  9, '2025-06-14T15:05:00', N'Shipped'),
    (32,  2, '2025-07-03T11:20:00', N'Shipped'),
    (33,  5, '2025-07-22T17:35:00', N'Shipped'),
    (34,  6, '2025-08-08T09:50:00', N'Shipped'),
    (35, 10, '2025-08-27T20:10:00', N'Shipped'),
    (36,  7, '2025-09-13T13:45:00', N'Shipped'),
    (37,  1, '2025-10-01T16:30:00', N'Shipped'),
    (38,  8, '2025-10-19T10:05:00', N'Shipped'),
    (39, 11, '2025-11-06T19:25:00', N'Pending'),
    (40,  3, '2025-11-24T08:40:00', N'Pending'),
    (41, 12, '2025-12-12T14:15:00', N'Pending'),
    (42,  9, '2025-12-28T22:50:00', N'Pending');
SET IDENTITY_INSERT dbo.Orders OFF;

------------------------------------------------------------------------------------------------
-- Order items (UnitPrice is below today's price where the game was on sale)
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.OrderItems ON;
INSERT INTO dbo.OrderItems (OrderItemId, OrderId, ProductId, Quantity, UnitPrice) VALUES
    ( 1,  1,  1, 1, 29.99),
    ( 2,  1,  7, 2,  7.99),
    ( 3,  2, 12, 1, 24.99),
    ( 4,  3, 14, 1, 44.99),
    ( 5,  3,  6, 1, 14.99),
    ( 6,  4, 11, 1, 34.99),
    ( 7,  5,  3, 2, 19.99),
    ( 8,  5, 17, 1, 19.99),
    ( 9,  6,  2, 1, 59.99),
    (10,  7,  8, 1, 19.99),
    (11,  7,  7, 1,  7.99),
    (12,  8, 15, 3, 12.99),
    (13,  9, 18, 1, 24.99),
    (14,  9,  6, 2, 14.99),
    (15, 10,  1, 1, 24.99),
    (16, 10,  3, 1, 19.99),
    (17, 11, 20, 1, 14.99),
    (18, 11, 17, 1, 19.99),
    (19, 12,  2, 1, 59.99),
    (20, 13, 11, 1, 34.99),
    (21, 13, 12, 1, 24.99),
    (22, 14, 15, 1, 12.99),
    (23, 14,  8, 1, 19.99),
    (24, 15, 14, 1, 44.99),
    (25, 16,  2, 1, 59.99),
    (26, 16,  7, 1,  7.99),
    (27, 17, 18, 2, 24.99),
    (28, 18,  1, 1, 29.99),
    (29, 18, 15, 2, 12.99),
    (30, 19, 10, 1, 49.99),
    (31, 20, 10, 1, 49.99),
    (32, 20, 20, 1, 14.99),
    (33, 21, 16, 1, 29.99),
    (34, 21,  6, 1, 14.99),
    (35, 22, 10, 1, 44.99),
    (36, 22, 11, 1, 29.99),
    (37, 23, 17, 2, 19.99),
    (38, 24,  5, 1, 39.99),
    (39, 25,  5, 1, 39.99),
    (40, 25,  3, 1, 19.99),
    (41, 26, 16, 1, 29.99),
    (42, 26, 14, 1, 39.99),
    (43, 27, 13, 1, 69.99),
    (44, 28, 13, 1, 69.99),
    (45, 28,  8, 1, 19.99),
    (46, 29,  2, 1, 59.99),
    (47, 29, 15, 1, 12.99),
    (48, 30, 18, 1, 24.99),
    (49, 30, 20, 2, 14.99),
    (50, 31, 10, 1, 49.99),
    (51, 31, 12, 1, 24.99),
    (52, 32, 19, 1, 34.99),
    (53, 32,  7, 3,  7.99),
    (54, 33,  5, 2, 39.99),
    (55, 34, 13, 1, 69.99),
    (56, 35,  1, 2, 29.99),
    (57, 35, 16, 1, 29.99),
    (58, 36, 19, 1, 34.99),
    (59, 36, 17, 1, 19.99),
    (60, 37, 11, 1, 34.99),
    (61, 37,  6, 1, 14.99),
    (62, 38,  2, 1, 59.99),
    (63, 38,  5, 1, 39.99),
    (64, 39, 13, 1, 69.99),
    (65, 40, 15, 2, 12.99),
    (66, 41, 19, 1, 34.99),
    (67, 42,  8, 1, 19.99),
    (68, 42, 10, 1, 49.99);
SET IDENTITY_INSERT dbo.OrderItems OFF;

------------------------------------------------------------------------------------------------
-- Reviews (Rating is a tinyint: watch out for integer math when you average it)
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Reviews ON;
INSERT INTO dbo.Reviews (ReviewId, ProductId, CustomerId, Rating, Comment, CreatedOn) VALUES
    ( 1,  1,  1, 5, N'Fast, loud, and I cannot stop playing.',     '2024-01-20T10:00:00'),
    ( 2,  1,  8, 4, N'Great handling, short campaign.',            '2024-06-20T18:30:00'),
    ( 3,  1, 12, 4, NULL,                                          '2024-11-05T21:15:00'),
    ( 4,  1, 10, 5, N'Best racer I have played in years.',         '2025-09-02T19:40:00'),
    ( 5, 12,  2, 5, N'A cozy, sprawling adventure.',               '2024-02-01T12:00:00'),
    ( 6, 12, 10, 3, N'Pretty, but the combat drags.',              '2024-08-15T09:20:00'),
    ( 7, 14,  3, 4, NULL,                                          '2024-02-20T14:45:00'),
    ( 8, 14,  4, 5, N'Deep and punishing in the best way.',        '2024-09-20T22:10:00'),
    ( 9,  6,  3, 4, N'Relaxing puzzles with a great soundtrack.',  '2024-02-21T08:05:00'),
    (10, 11,  1, 5, N'Spooky and beautiful.',                      '2024-03-10T20:00:00'),
    (11, 11, 10, 4, NULL,                                          '2024-08-10T16:35:00'),
    (12, 11,  7, 4, N'Loved the lantern mechanic.',                '2025-01-20T11:50:00'),
    (13,  2,  9, 3, N'Fun co-op, buggy at launch.',                '2024-07-30T13:25:00'),
    (14,  2, 11, 4, N'Patches fixed most of my issues.',           '2024-10-01T07:45:00'),
    (15,  2, 12, 2, N'Too expensive for what you get.',            '2025-05-20T17:05:00'),
    (16, 10,  9, 5, N'Masterpiece.',                               '2024-12-15T23:00:00'),
    (17, 10,  7, 5, NULL,                                          '2025-01-15T15:30:00'),
    (18, 13, 11, 4, N'Huge world, a bit slow to start.',           '2025-04-20T10:10:00'),
    (19, 13,  1, 5, N'Worth every credit.',                        '2025-05-01T19:55:00'),
    (20, 13,  6, 5, N'Lost a whole weekend to this.',              '2025-08-20T12:40:00'),
    (21, 15,  2, 3, N'Good on the bus, shallow at home.',          '2024-05-10T08:15:00'),
    (22, 15, 12, 4, NULL,                                          '2024-11-10T18:00:00'),
    (23, 15,  1, 3, N'Fine for the price.',                        '2024-08-25T21:30:00'),
    (24, 18,  7, 4, N'Scratches the city-builder itch.',           '2024-06-01T09:00:00'),
    (25, 18,  5, 2, N'Traffic AI is broken.',                      '2024-10-20T14:20:00'),
    (26, 17,  4, 4, NULL,                                          '2024-03-20T16:00:00'),
    (27, 17,  8, 5, N'My comfort game.',                           '2025-02-05T20:25:00'),
    (28,  7,  1, 4, N'Clever little puzzles.',                     '2024-01-25T07:30:00'),
    (29,  7,  2, 3, NULL,                                          '2025-07-10T22:45:00'),
    (30, 16,  2, 4, N'Great naval battles.',                       '2025-01-05T13:00:00'),
    (31, 19,  7, 5, N'Gorgeous underwater base building.',         '2025-09-20T10:30:00'),
    (32,  5, 10, 4, NULL,                                          '2025-03-05T18:50:00');
SET IDENTITY_INSERT dbo.Reviews OFF;

------------------------------------------------------------------------------------------------
-- Employees (a small org chart for the recursive CTE exercise)
------------------------------------------------------------------------------------------------
SET IDENTITY_INSERT dbo.Employees ON;
INSERT INTO dbo.Employees (EmployeeId, FullName, Title, ManagerId, HireDate) VALUES
    ( 1, N'Dana Whitfield', N'Chief Executive Officer', NULL, '2019-02-01'),
    ( 2, N'Marcus Hale',    N'Head of Operations',      1,    '2019-06-15'),
    ( 3, N'Priya Raman',    N'Head of Technology',      1,    '2019-09-01'),
    ( 4, N'Tom Becker',     N'Warehouse Manager',       2,    '2020-03-10'),
    ( 5, N'Elena Petrova',  N'Support Lead',            2,    '2020-11-23'),
    ( 6, N'Sam Ortiz',      N'Picker',                  4,    '2021-04-05'),
    ( 7, N'Kai Moreno',     N'Picker',                  4,    '2022-08-29'),
    ( 8, N'Ruth Ng',        N'Support Agent',           5,    '2021-07-19'),
    ( 9, N'Jonas Falk',     N'Backend Developer',       3,    '2020-05-04'),
    (10, N'Ivy Chen',       N'Data Engineer',           3,    '2022-01-17'),
    (11, N'Leo Park',       N'Junior Developer',        9,    '2024-07-01');
SET IDENTITY_INSERT dbo.Employees OFF;
GO
