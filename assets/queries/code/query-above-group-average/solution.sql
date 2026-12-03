-- Compare a row with its group average
-- Return assigned employees earning more than their own department’s average salary. Include department ID and the average for explanation; sort by employee ID.
SET search_path TO query_lab;

WITH a AS (SELECT department_id,avg(salary) AS average_salary FROM employees
 WHERE department_id IS NOT NULL GROUP BY department_id)
SELECT e.id,e.name,e.department_id,a.average_salary FROM employees e
JOIN a ON a.department_id=e.department_id WHERE e.salary>a.average_salary ORDER BY e.id;
