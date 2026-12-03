-- Calculate a continuous median including even-sized groups
-- For each non-null department, return the continuous median salary. For an even headcount, average the two middle salaries; round to two decimals.
SET search_path TO query_lab;

SELECT department_id,round((percentile_cont(0.5) WITHIN GROUP (ORDER BY salary))::numeric,2) AS median_salary
FROM employees WHERE department_id IS NOT NULL GROUP BY department_id ORDER BY department_id;
