
use Reservation
go
-- Insert States first
INSERT INTO States (Name) VALUES
('Alabama'),
('Alaska'),
('Arizona'),
('Arkansas'),
('California'),
('Colorado'),
('Connecticut'),
('Delaware'),
('Florida'),
('Georgia'),
('Hawaii'),
('Idaho'),
('Illinois'),
('Indiana'),
('Iowa'),
('Kansas'),
('Kentucky'),
('Louisiana'),
('Maine'),
('Maryland'),
('Massachusetts'),
('Michigan'),
('Minnesota'),
('Mississippi'),
('Missouri'),
('Montana'),
('Nebraska'),
('Nevada'),
('New Hampshire'),
('New Jersey'),
('New Mexico'),
('New York'),
('North Carolina'),
('North Dakota'),
('Ohio'),
('Oklahoma'),
('Oregon'),
('Pennsylvania'),
('Rhode Island'),
('South Carolina'),
('South Dakota'),
('Tennessee'),
('Texas'),
('Utah'),
('Vermont'),
('Virginia'),
('Washington'),
('West Virginia'),
('Wisconsin'),
('Wyoming');

-- Insert Cities (assuming States table has Id starting from 1)
-- Note: Replace @StateId with actual state ID from your database
INSERT INTO Cities (Name, stateId) VALUES
-- Alabama (1)
('Birmingham', 1),
('Montgomery', 1),
('Mobile', 1),
('Huntsville', 1),
('Tuscaloosa', 1),

-- Alaska (2)
('Anchorage', 2),
('Fairbanks', 2),
('Juneau', 2),
('Sitka', 2),
('Ketchikan', 2),

-- Arizona (3)
('Phoenix', 3),
('Tucson', 3),
('Mesa', 3),
('Chandler', 3),
('Scottsdale', 3),

-- Arkansas (4)
('Little Rock', 4),
('Fort Smith', 4),
('Fayetteville', 4),
('Springdale', 4),
('Jonesboro', 4),

-- California (5)
('Los Angeles', 5),
('San Diego', 5),
('San Jose', 5),
('San Francisco', 5),
('Sacramento', 5),

-- Colorado (6)
('Denver', 6),
('Colorado Springs', 6),
('Aurora', 6),
('Fort Collins', 6),
('Boulder', 6),

-- Connecticut (7)
('Bridgeport', 7),
('New Haven', 7),
('Stamford', 7),
('Hartford', 7),
('Waterbury', 7),

-- Delaware (8)
('Wilmington', 8),
('Dover', 8),
('Newark', 8),
('Middletown', 8),
('Smyrna', 8),

-- Florida (9)
('Miami', 9),
('Orlando', 9),
('Tampa', 9),
('Jacksonville', 9),
('Tallahassee', 9),

-- Georgia (10)
('Atlanta', 10),
('Augusta', 10),
('Savannah', 10),
('Columbus', 10),
('Macon', 10),

-- Hawaii (11)
('Honolulu', 11),
('Hilo', 11),
('Kailua', 11),
('Kapolei', 11),
('Kahului', 11),

-- Idaho (12)
('Boise', 12),
('Meridian', 12),
('Nampa', 12),
('Idaho Falls', 12),
('Pocatello', 12),

-- Illinois (13)
('Chicago', 13),
('Aurora', 13),
('Naperville', 13),
('Springfield', 13),
('Peoria', 13),

-- Indiana (14)
('Indianapolis', 14),
('Fort Wayne', 14),
('Evansville', 14),
('South Bend', 14),
('Carmel', 14),

-- Iowa (15)
('Des Moines', 15),
('Cedar Rapids', 15),
('Davenport', 15),
('Sioux City', 15),
('Iowa City', 15),

-- Kansas (16)
('Wichita', 16),
('Overland Park', 16),
('Kansas City', 16),
('Topeka', 16),
('Olathe', 16),

-- Kentucky (17)
('Louisville', 17),
('Lexington', 17),
('Bowling Green', 17),
('Owensboro', 17),
('Covington', 17),

-- Louisiana (18)
('New Orleans', 18),
('Baton Rouge', 18),
('Shreveport', 18),
('Lafayette', 18),
('Lake Charles', 18),

-- Maine (19)
('Portland', 19),
('Lewiston', 19),
('Bangor', 19),
('South Portland', 19),
('Auburn', 19),

-- Maryland (20)
('Baltimore', 20),
('Frederick', 20),
('Rockville', 20),
('Gaithersburg', 20),
('Annapolis', 20),

-- Massachusetts (21)
('Boston', 21),
('Worcester', 21),
('Springfield', 21),
('Cambridge', 21),
('Lowell', 21),

-- Michigan (22)
('Detroit', 22),
('Grand Rapids', 22),
('Lansing', 22),
('Ann Arbor', 22),
('Flint', 22),

-- Minnesota (23)
('Minneapolis', 23),
('Saint Paul', 23),
('Rochester', 23),
('Duluth', 23),
('Bloomington', 23),

-- Mississippi (24)
('Jackson', 24),
('Gulfport', 24),
('Southaven', 24),
('Hattiesburg', 24),
('Biloxi', 24),

-- Missouri (25)
('Kansas City', 25),
('St. Louis', 25),
('Springfield', 25),
('Columbia', 25),
('Independence', 25),

-- Montana (26)
('Billings', 26),
('Missoula', 26),
('Great Falls', 26),
('Bozeman', 26),
('Butte', 26),

-- Nebraska (27)
('Omaha', 27),
('Lincoln', 27),
('Bellevue', 27),
('Grand Island', 27),
('Kearney', 27),

-- Nevada (28)
('Las Vegas', 28),
('Henderson', 28),
('Reno', 28),
('North Las Vegas', 28),
('Sparks', 28),

-- New Hampshire (29)
('Manchester', 29),
('Nashua', 29),
('Concord', 29),
('Derry', 29),
('Dover', 29),

-- New Jersey (30)
('Newark', 30),
('Jersey City', 30),
('Paterson', 30),
('Elizabeth', 30),
('Trenton', 30),

-- New Mexico (31)
('Albuquerque', 31),
('Las Cruces', 31),
('Rio Rancho', 31),
('Santa Fe', 31),
('Roswell', 31),

-- New York (32)
('New York City', 32),
('Buffalo', 32),
('Rochester', 32),
('Syracuse', 32),
('Albany', 32),

-- North Carolina (33)
('Charlotte', 33),
('Raleigh', 33),
('Greensboro', 33),
('Durham', 33),
('Winston-Salem', 33),

-- North Dakota (34)
('Fargo', 34),
('Bismarck', 34),
('Grand Forks', 34),
('Minot', 34),
('West Fargo', 34),

-- Ohio (35)
('Columbus', 35),
('Cleveland', 35),
('Cincinnati', 35),
('Toledo', 35),
('Akron', 35),

-- Oklahoma (36)
('Oklahoma City', 36),
('Tulsa', 36),
('Norman', 36),
('Broken Arrow', 36),
('Edmond', 36),

-- Oregon (37)
('Portland', 37),
('Salem', 37),
('Eugene', 37),
('Gresham', 37),
('Hillsboro', 37),

-- Pennsylvania (38)
('Philadelphia', 38),
('Pittsburgh', 38),
('Allentown', 38),
('Erie', 38),
('Harrisburg', 38),

-- Rhode Island (39)
('Providence', 39),
('Warwick', 39),
('Cranston', 39),
('Pawtucket', 39),
('East Providence', 39),

-- South Carolina (40)
('Columbia', 40),
('Charleston', 40),
('North Charleston', 40),
('Mount Pleasant', 40),
('Rock Hill', 40),

-- South Dakota (41)
('Sioux Falls', 41),
('Rapid City', 41),
('Aberdeen', 41),
('Brookings', 41),
('Watertown', 41),

-- Tennessee (42)
('Nashville', 42),
('Memphis', 42),
('Knoxville', 42),
('Chattanooga', 42),
('Clarksville', 42),

-- Texas (43)
('Houston', 43),
('Dallas', 43),
('Austin', 43),
('San Antonio', 43),
('Fort Worth', 43),

-- Utah (44)
('Salt Lake City', 44),
('West Valley City', 44),
('Provo', 44),
('West Jordan', 44),
('Orem', 44),

-- Vermont (45)
('Burlington', 45),
('South Burlington', 45),
('Rutland', 45),
('Barre', 45),
('Montpelier', 45),

-- Virginia (46)
('Virginia Beach', 46),
('Norfolk', 46),
('Richmond', 46),
('Arlington', 46),
('Newport News', 46),

-- Washington (47)
('Seattle', 47),
('Spokane', 47),
('Tacoma', 47),
('Vancouver', 47),
('Bellevue', 47),

-- West Virginia (48)
('Charleston', 48),
('Huntington', 48),
('Morgantown', 48),
('Parkersburg', 48),
('Wheeling', 48),

-- Wisconsin (49)
('Milwaukee', 49),
('Madison', 49),
('Green Bay', 49),
('Kenosha', 49),
('Racine', 49),

-- Wyoming (50)
('Cheyenne', 50),
('Casper', 50),
('Laramie', 50),
('Gillette', 50),
('Rock Springs', 50);

-- Seed Clients table
INSERT INTO Clients ( email_address, first_name, last_name, birth_day, gender, phone_number, street_address, apt_suite, zip_code, cityID, stateID)
VALUES
('john.doe@email.com', 'John', 'Doe', '1985-03-15', 1, '555-123-4567', '123 Main St', 'Apt 4B', '90210', 1, 5),
('jane.smith@email.com', 'Jane', 'Smith', '1990-07-22', 2, '555-234-5678', '456 Oak Ave', NULL, '60601', 13, 13),
('michael.johnson@email.com', 'Michael', 'Johnson', '1978-11-05', 1, '555-345-6789', '789 Pine Rd', 'Ste 200', '77001', 20, 43),
('emily.williams@email.com', 'Emily', 'Williams', '1995-02-18', 2, '555-456-7890', '321 Elm St', NULL, '10001', 33, 32),
('david.brown@email.com', 'David', 'Brown', '1982-09-30', 1, '555-567-8901', '654 Maple Dr', 'Unit 12', '30301', 1, 10),
('sarah.davis@email.com', 'Sarah', 'Davis', '1988-12-12', 2, '555-678-9012', '987 Cedar Ln', NULL, '94101', 19, 5),
('robert.miller@email.com', 'Robert', 'Miller', '1975-05-25', 1, '555-789-0123', '147 Birch Blvd', 'Apt 3C', '75201', 1, 43),
('jennifer.wilson@email.com', 'Jennifer', 'Wilson', '1992-08-14', 2, '555-890-1234', '258 Spruce Way', NULL, '98101', 1, 47),
('william.moore@email.com', 'William', 'Moore', '1980-04-02', 1, '555-901-2345', '369 Fir Ct', 'Ste 150', '19101', 1, 38),
( 'lisa.taylor@email.com', 'Lisa', 'Taylor', '1987-10-19', 2, '555-012-3456', '753 Willow St', 'Floor 2', '33101', 1, 9),
( 'james.anderson@email.com', 'James', 'Anderson', '1973-06-28', 1, '555-123-7890', '951 Ash Ave', NULL, '85001', 1, 3),
( 'patricia.thomas@email.com', 'Patricia', 'Thomas', '1991-01-07', 2, '555-234-8901', '159 Poplar Rd', 'Apt 5A', '02101', 23, 21),
( 'charles.jackson@email.com', 'Charles', 'Jackson', '1984-09-17', 1, '555-345-9012', '753 Magnolia Ln', NULL, '48201', 1, 22),
( 'elizabeth.white@email.com', 'Elizabeth', 'White', '1993-04-23', 2, '555-456-0123', '357 Cypress Dr', 'Ste 300', '55401', 26, 23),
( 'thomas.harris@email.com', 'Thomas', 'Harris', '1979-12-01', 1, '555-567-1234', '159 Beech St', 'Unit 8', '63101', 22, 25),
( 'susan.martin@email.com', 'Susan', 'Martin', '1986-07-11', 2, '555-678-2345', '753 Sycamore Ave', NULL, '37201', 1, 42),
( 'christopher.thompson@email.com', 'Christopher', 'Thompson', '1981-02-28', 1, '555-789-3456', '951 Hickory Way', 'Apt 7D', '80201', 1, 6),
( 'karen.garcia@email.com', 'Karen', 'Garcia', '1994-05-09', 2, '555-890-4567', '357 Redwood Blvd', 'Ste 45', '89101', 1, 28),
( 'daniel.martinez@email.com', 'Daniel', 'Martinez', '1977-08-21', 1, '555-901-5678', '258 Palm St', NULL, '96801', 1, 11),
( 'nancy.robinson@email.com', 'Nancy', 'Robinson', '1989-11-30', 2, '555-012-6789', '147 Sequoia Ln', 'Apt 2E', '20001', 1, 20);

-- Seed Rooms
INSERT INTO Rooms ( RoomType, RoomFloor, RoomNumber) VALUES
(149, 1, 101),
(149, 1, 102),
(149, 1, 103),
(149, 1, 104),
(299, 1, 105),
(299, 1, 106),
(299, 2, 201),
(299, 2, 202),
(399, 2, 203),
( 399, 2, 204),
( 399, 2, 205),
( 499, 3, 301),
( 499, 3, 302),
( 349, 3, 303),
( 349, 3, 304),
( 149, 4, 401),
( 149, 4, 402),
( 299, 4, 403),
( 299, 5, 501),
( 399, 5, 502);

-- Seed PaymentCards (CardType: 0=Visa, 1=Master, 2=Discover, 3=Unknown)
-- (PaymentType: 0=Credit, 1=Debit)
INSERT INTO Cards(PaymentType, CardType, CardNumber, CardExp, CardCvc) VALUES
(0, 0, '4532758901234567', '12/25', '123'),
(0, 1, '5424180123456789', '08/26', '456'),
(1, 0, '4716234567890123', '04/24', '789'),
(0, 2, '6011345678901234', '10/25', '234'),
(1, 1, '5321456789012345', '02/27', '567'),
(0, 0, '4912345678901234', '06/24', '890'),
(1, 0, '4532789012345678', '11/26', '345'),
(0, 1, '5189234567890123', '03/25', '678'),
(0, 2, '6011567890123456', '09/24', '901'),
( 1, 1, '5456789012345678', '01/28', '234'),
( 0, 0, '4716345678901234', '07/26', '567'),
( 0, 3, '1234567890123456', '05/25', '890'),
( 1, 0, '4923456789012345', '12/26', '123'),
( 0, 1, '5367890123456789', '08/27', '456'),
( 1, 2, '6011678901234567', '04/25', '789');

-- Seed Reservations
-- Assuming clientId from 1-20, roomID from 1-20, cardID from 1-15
INSERT INTO Reservations ( roomID, ArrivalTime, LeavingTime, NumberOfGuests, CheckIn, SupplyStatus, TotalBill, CardID, clientId) VALUES
(1, '2024-01-15 14:00:00', '2024-01-18 11:00:00', 1, 1, 1, 447.00, 1, 1),
(5, '2024-02-10 15:30:00', '2024-02-14 10:00:00', 2, 1, 1, 1196.00, 2, 2),
(9, '2024-03-05 13:00:00', '2024-03-08 12:00:00', 3, 1, 1, 1197.00, 3, 3),
(12, '2024-01-20 16:00:00', '2024-01-25 11:00:00', 4, 1, 1, 2495.00, 4, 4),
(14, '2024-02-15 14:30:00', '2024-02-17 10:30:00', 2, 1, 1, 698.00, 5, 5),
(2, '2024-03-12 12:00:00', '2024-03-15 11:00:00', 1, 1, 1, 447.00, 6, 6),
(7, '2024-01-25 15:00:00', '2024-01-28 10:00:00', 2, 1, 0, 897.00, 7, 7),
(10, '2024-02-20 14:00:00', '2024-02-23 12:00:00', 3, 0, 0, 1197.00, 8, 8),
(15, '2024-03-18 13:30:00', '2024-03-21 11:30:00', 2, 1, 1, 1047.00, 9, 9),
( 3, '2024-04-01 16:00:00', '2024-04-04 10:00:00', 1, 0, 0, 447.00, 10, 10),
( 8, '2024-04-10 14:00:00', '2024-04-14 11:00:00', 2, 1, 1, 1196.00, 11, 11),
( 11, '2024-04-15 15:30:00', '2024-04-18 12:00:00', 4, 1, 1, 1197.00, 12, 12),
( 13, '2024-05-01 13:00:00', '2024-05-05 10:30:00', 3, 1, 1, 1996.00, 13, 13),
( 16, '2024-05-10 12:30:00', '2024-05-12 11:00:00', 1, 1, 0, 298.00, 14, 14),
( 17, '2024-05-20 15:00:00', '2024-05-23 10:00:00', 1, 0, 0, 447.00, 15, 15),
( 18, '2024-06-05 14:00:00', '2024-06-09 12:00:00', 2, 1, 1, 1196.00, 1, 16),
( 19, '2024-06-15 16:30:00', '2024-06-18 11:30:00', 2, 1, 1, 897.00, 2, 17),
( 20, '2024-06-25 13:00:00', '2024-06-28 10:00:00', 3, 1, 1, 1197.00, 3, 18),
( 4, '2024-07-01 14:30:00', '2024-07-03 11:00:00', 1, 1, 1, 298.00, 4, 19),
( 6, '2024-07-10 15:00:00', '2024-07-14 12:00:00', 2, 0, 0, 1196.00, 5, 20);


-- Seed Services
-- Breakfast, Lunch, Dinner values represent quantities (0-5 typically)
INSERT INTO FoodSelections ( BreakFast, Lunch, Dinner, Cleaning, Towel, SweetSurprise, ReservationId) VALUES
( 2, 1, 2, 1, 1, 0, 1),
( 3, 2, 3, 1, 1, 1, 2),
( 2, 2, 2, 1, 1, 0, 3),
( 4, 3, 4, 1, 1, 1, 4),
( 1, 1, 2, 1, 1, 0, 5),
( 2, 1, 1, 1, 1, 0, 6),
( 2, 2, 2, 0, 0, 1, 7),
( 0, 0, 0, 0, 0, 0, 8),
( 3, 2, 3, 1, 1, 1, 9),
( 1, 0, 1, 0, 0, 0, 10),
( 3, 2, 3, 1, 1, 1, 11),
( 2, 2, 2, 1, 1, 0, 12),
( 4, 3, 4, 1, 1, 1, 13),
( 1, 0, 1, 0, 0, 0, 14),
( 2, 1, 2, 1, 0, 0, 15),
( 3, 2, 3, 1, 1, 1, 16),
( 2, 1, 2, 1, 1, 0, 17),
( 3, 2, 3, 1, 1, 1, 18),
( 1, 1, 1, 1, 1, 0, 19),
( 2, 1, 2, 0, 0, 1, 20);

-- Note: FoodBill is calculated as (BreakFast + Lunch + Dinner) * 25 (assuming $25 per meal)
-- Actual calculation would be done in application logic

