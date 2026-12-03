-- Return exactly up to two employees per department
-- For each non-null department, return up to two employees with the highest salary. Break equal-salary ties by lower ID. Sort departments ascending, then salary descending and ID ascending.
SET search_path TO query_lab;

WITH r AS (SELECT id,department_id,salary,row_number() OVER
 (PARTITION BY department_id ORDER BY salary DESC,id) AS position
 FROM employees WHERE department_id IS NOT NULL)
SELECT department_id,id,salary FROM r WHERE position<=2 ORDER BY department_id,salary DESC,id;
