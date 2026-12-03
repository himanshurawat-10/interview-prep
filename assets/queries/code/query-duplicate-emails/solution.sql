-- Detect duplicate non-null email values
-- Find non-null email strings used by more than one employee. Use exact stored string equality and return email and occurrence count.
SET search_path TO query_lab;

SELECT email,count(*) AS occurrences FROM employees WHERE email IS NOT NULL GROUP BY email HAVING count(*)>1 ORDER BY email COLLATE "C";
