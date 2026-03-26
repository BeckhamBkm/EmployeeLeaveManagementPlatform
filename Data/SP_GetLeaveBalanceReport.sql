USE [EmployeeLeaveManagementDb]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE SP_GetLeaveBalanceReport
    @EmployeeId INT = NULL
AS
BEGIN

WITH LeaveUsage AS
(
    SELECT 
        lr.EmployeeId,
        lr.LeaveTypeId,
        SUM(DATEDIFF(DAY, lr.StartDate, lr.EndDate) + 1) AS DaysUsed
    FROM LeaveRequests lr
    WHERE lr.Status = 1
    AND YEAR(lr.StartDate) = YEAR(GETDATE())
    GROUP BY lr.EmployeeId, lr.LeaveTypeId
),

PendingCounts AS
(
    SELECT 
        lr.EmployeeId,
        lr.LeaveTypeId,
        COUNT(*) AS PendingRequests
    FROM LeaveRequests lr
    WHERE lr.Status = 0
    GROUP BY lr.EmployeeId, lr.LeaveTypeId
)

SELECT
    e.FullName AS EmployeeName,
    e.Department,
    lt.Name AS LeaveType,
    lt.DefaultDays AS TotalEntitledDays,

    ISNULL(lu.DaysUsed,0) AS DaysUsed,

    CASE
        WHEN lt.DefaultDays - ISNULL(lu.DaysUsed,0) < 0
        THEN 0
        ELSE lt.DefaultDays - ISNULL(lu.DaysUsed,0)
    END AS DaysRemaining,

    ISNULL(pc.PendingRequests,0) AS PendingRequests,

    CAST(
		ROW_NUMBER() OVER (
        PARTITION BY e.Department
        ORDER BY ISNULL(lu.DaysUsed,0) DESC
		) AS INT
    ) AS DepartmentLeaveRank

FROM Employees e
CROSS JOIN LeaveTypes lt

LEFT JOIN LeaveUsage lu
    ON e.Id = lu.EmployeeId
    AND lt.Id = lu.LeaveTypeId

LEFT JOIN PendingCounts pc
    ON e.Id = pc.EmployeeId
    AND lt.Id = pc.LeaveTypeId

WHERE (@EmployeeId IS NULL OR e.Id = @EmployeeId)

ORDER BY e.FullName, lt.Name

END
