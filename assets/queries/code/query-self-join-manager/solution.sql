-- Compare employees with their managers
-- Find employees whose salary is strictly greater than their direct manager’s salary. Return employee and manager names and both salaries.
SET search_path TO query_lab;

SELECT e.name AS employee,m.name AS manager,e.salary,m.salary AS manager_salary FROM employees e JOIN employees m ON m.id=e.manager_id WHERE e.salary>m.salary ORDER BY e.id;
