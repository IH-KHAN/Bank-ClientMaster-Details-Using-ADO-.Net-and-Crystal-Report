-- This finds the highest existing ID and sets the counter to that
DBCC CHECKIDENT ('Branch', RESEED);
-- This forces the counter to match the highest existing ID (340)
DBCC CHECKIDENT ('Branch', RESEED, 340);