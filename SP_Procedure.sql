CREATE PROCEDURE sp_Employee_CRUD
    @Action VARCHAR(20),            -- 'INSERT', 'UPDATE', 'DELETE', 'SELECT'
    @EmployeeID INT = 0,            -- Default to 0 for Insert
    @BranchID INT = NULL,
    @EmployeeName VARCHAR(100) = NULL,
    @Designation VARCHAR(50) = NULL
AS
BEGIN
    -- 1. SELECT ALL
    IF @Action = 'SELECT'
    BEGIN
        SELECT E.EmployeeID, E.EmployeeName, E.Designation, B.BranchName, E.BranchID
        FROM Employee E
        LEFT JOIN Branch B ON E.BranchID = B.BranchID
    END

    -- 2. INSERT
    IF @Action = 'INSERT'
    BEGIN
        INSERT INTO Employee(EmployeeName, Designation, BranchID)
        VALUES (@EmployeeName, @Designation, @BranchID)
    END

    -- 3. UPDATE
    IF @Action = 'UPDATE'
    BEGIN
        UPDATE Employee
        SET EmployeeName = @EmployeeName, 
            Designation = @Designation, 
            BranchID = @BranchID
        WHERE EmployeeID = @EmployeeID
    END

    -- 4. DELETE
    IF @Action = 'DELETE'
    BEGIN
        DELETE FROM Employee WHERE EmployeeID = @EmployeeID
    END
END