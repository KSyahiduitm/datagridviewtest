
-- OUTSTANDING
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
WHERE al.AccountName Like 'AR JOB%'
ORDER BY 
    al.AccountCode;
