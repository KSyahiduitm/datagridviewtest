
-- Payment forthe month of january 2026
SELECT 
    ae.Folio,
    ae.Particular,
    ae.EntryDate,
    ae.Sides,
    ae.Amount
FROM AccountEntry AS ae
WHERE ae.AccountCode = 'AR-JOB0371';

-- Salaray for the month of january 2026
SELECT 
    ae.Folio,
    ae.Particular,
    ae.EntryDate,
    ae.Sides,
    ae.Amount
FROM AccountEntry AS ae
WHERE ae.AccountCode LIKE 'WAGE-EMP%' and ae.EntryDate >= '2026-01-01' AND ae.EntryDate <= '2026-01-31';


-- SETTLED
SELECT
    al.AccountName,
    al.AccountCode,
    t.TotalDebit,
    t.TotalCredit
FROM AccountLedger AS al
OUTER APPLY (
    SELECT 
        ISNULL(SUM(CASE WHEN ae.Sides = 'Debit' THEN ae.Amount ELSE 0 END), 0) AS TotalDebit,
        ISNULL(SUM(CASE WHEN ae.Sides = 'Credit' THEN ae.Amount ELSE 0 END), 0) AS TotalCredit
    FROM AccountEntry AS ae
    WHERE ae.AccountCode = al.AccountCode
) AS t
WHERE al.AccountName Like 'AR JOB%' AND (t.TotalDebit - t.TotalCredit) <= 0
ORDER BY 
    al.AccountCode;


SELECT
    *
FROM AccountEntry AS ae
WHERE
    ae.Sides = 'Debit';

-- Outstanding
SELECT
    al.AccountName,
    al.AccountCode,
    t.TotalDebit,
    t.TotalCredit,
    t.TotalDebit - t.TotalCredit AS 'Outstanding Balance'
FROM AccountLedger AS al
OUTER APPLY (
    SELECT 
        ISNULL(SUM(CASE WHEN ae.Sides = 'Debit' THEN ae.Amount ELSE 0 END), 0) AS TotalDebit,
        ISNULL(SUM(CASE WHEN ae.Sides = 'Credit' THEN ae.Amount ELSE 0 END), 0) AS TotalCredit
    FROM AccountEntry AS ae
    WHERE ae.AccountCode = al.AccountCode
) AS t
WHERE al.AccountName Like 'AR JOB%' AND (t.TotalDebit - t.TotalCredit) > 0
ORDER BY 
    al.AccountCode;

-- payment made by outstanding accounts
WITH OutstandingAccounts AS (
    SELECT
        al.AccountCode,
        al.AccountName,
        ISNULL(SUM(CASE WHEN ae.Sides = 'Debit' THEN ae.Amount ELSE 0 END), 0) AS TotalDebit,
        ISNULL(SUM(CASE WHEN ae.Sides = 'Credit' THEN ae.Amount ELSE 0 END), 0) AS TotalCredit
    FROM AccountLedger AS al
    LEFT JOIN AccountEntry AS ae 
        ON ae.AccountCode = al.AccountCode
    WHERE al.AccountName LIKE 'AR JOB%'
    GROUP BY 
        al.AccountCode, 
        al.AccountName
    HAVING 
        ISNULL(SUM(CASE WHEN ae.Sides = 'Debit' THEN ae.Amount ELSE 0 END), 0) - 
        ISNULL(SUM(CASE WHEN ae.Sides = 'Credit' THEN ae.Amount ELSE 0 END), 0) > 0
)
SELECT
    oa.AccountCode,
    oa.AccountName,
    oa.TotalDebit - oa.TotalCredit AS [Outstanding Balance],
    ae.Folio,
    ae.Particular,
    ae.EntryDate,
    ae.Sides,
    ae.Amount
FROM OutstandingAccounts AS oa
INNER JOIN AccountEntry AS ae 
    ON ae.AccountCode = oa.AccountCode
WHERE ae.Sides = 'Debit'
ORDER BY 
    oa.AccountCode, 
    ae.EntryDate;

-- dismissed employees
SELECT 
    *
FROM
    Employee AS e
WHERE e.EmployeeStatus = 'dismissed';

-- employee statuses
SELECT DISTINCT
    EmployeeStatus AS 'Possible statuses'
FROM
    Employee AS e


-- sum of sales this calendar
SELECT
    ae.Particular,
    ae.AccountCode
FROM AccountEntry AS ae
WHERE ae.EntryDate >= DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0)
AND ae.Sides = 'Credit' AND ae.AccountCode = 'ACC-REV';

-- sum of sales this calendar
SELECT
    ae.Particular,
    ae.AccountCode
FROM AccountEntry AS ae
WHERE ae.EntryDate >= DATEADD(month, DATEDIFF(month, 0, GETDATE()), 0)
AND ae.Sides = 'Debit' AND ae.AccountCode = 'ACC-COST'; -- AND ae.AccountCode = 'ACC-REV';

