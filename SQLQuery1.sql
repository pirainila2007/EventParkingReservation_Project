Create Database EventParkingReservationDb;

USE EventParkingReservationDb;
GO

SELECT CustomerId, Name, Email, Role
FROM Customers
WHERE Email = 'admin@gmail.com';

UPDATE Customers
SET Role = 'Admin'
WHERE Email = 'admin@gmail.com';

SELECT * FROM Events;