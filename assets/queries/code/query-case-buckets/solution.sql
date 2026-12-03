-- Classify rows using CASE and conditional expressions
-- Label salary >=110 as high, salary >=90 but below 110 as mid, and all lower salaries as low. Return ID and band by ID.
SET search_path TO query_lab;

SELECT id, CASE WHEN salary>=110 THEN 'high' WHEN salary>=90 THEN 'mid' ELSE 'low' END AS band FROM employees ORDER BY id;
