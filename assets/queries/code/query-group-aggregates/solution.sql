-- Group employees and calculate summaries
-- For each department with at least one assigned employee, return its ID, headcount and average salary. Exclude unassigned employees and sort by department ID.
SET search_path TO query_lab;

SELECT department_id,count(*) AS headcount,avg(salary) AS average_salary FROM employees WHERE department_id IS NOT NULL GROUP BY department_id ORDER BY department_id;
