-- OUTSTANDING
SELECT 
    al.AccountName,
    t.TotalDebit,
    t.TotalCredit,
    t.TotalDebit - t.TotalCredit AS 'Outstanding Balance (or Refund)'
FROM AccountLedger AS al
OUTER APPLY (
    SELECT 
        ISNULL(SUM(CASE WHEN ae.Sides = 'Debit' THEN ae.Amount ELSE 0 END), 0) AS TotalDebit,
        ISNULL(SUM(CASE WHEN ae.Sides = 'Credit' THEN ae.Amount ELSE 0 END), 0) AS TotalCredit
    FROM AccountEntry AS ae
    WHERE ae.AccountCode = al.AccountCode
) AS t
WHERE al.AccountName LIKE 'AR JOB%' And (t.TotalDebit - t.TotalCredit) > 0
ORDER BY 
    al.AccountCode;


-- SETTLED
SELECT
    al.AccountName,
    t.TotalDebit,
    t.TotalCredit,
    t.TotalDebit - t.TotalCredit AS 'Outstanding Balance (or Refund)'
FROM AccountLedger AS al
OUTER APPLY (
    SELECT 
        ISNULL(SUM(CASE WHEN ae.Sides = 'Debit' THEN ae.Amount ELSE 0 END), 0) AS TotalDebit,
        ISNULL(SUM(CASE WHEN ae.Sides = 'Credit' THEN ae.Amount ELSE 0 END), 0) AS TotalCredit
    FROM AccountEntry AS ae
    WHERE ae.AccountCode = al.AccountCode
) AS t
WHERE al.AccountName LIKE 'AR JOB%' And (t.TotalDebit - t.TotalCredit) > 0
ORDER BY 
    al.AccountCode;

-- GET SALARY FOR THE MONTH
SELECT
    *
FROM EmployeeAttendance As EA
