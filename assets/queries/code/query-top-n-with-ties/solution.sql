-- Return the top two distinct salary levels with all ties
-- For every non-null department, return all employees at its two highest distinct salary levels. Keep ties; order department ascending, salary descending, then ID ascending.
SET search_path TO query_lab;

WITH r AS (SELECT id,department_id,salary,dense_rank() OVER
 (PARTITION BY department_id ORDER BY salary DESC) AS salary_rank
 FROM employees WHERE department_id IS NOT NULL)
SELECT department_id,id,salary FROM r WHERE salary_rank<=2 ORDER BY department_id,salary DESC,id;
