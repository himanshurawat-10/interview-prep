-- Match related rows with an inner join
-- List every assigned employee with their department name. Omit employees without a department. Sort by employee ID.
SET search_path TO query_lab;

SELECT e.id,e.name,d.name AS department FROM employees e JOIN departments d ON d.id=e.department_id ORDER BY e.id;
