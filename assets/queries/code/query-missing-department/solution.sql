-- Filter missing values correctly
-- Find employees who have not been assigned a department. Return ID and name ordered by ID.
SET search_path TO query_lab;

SELECT id, name FROM employees WHERE department_id IS NULL ORDER BY id;
