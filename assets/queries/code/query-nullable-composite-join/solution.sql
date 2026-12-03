-- Make nullable composite-key equality explicit
-- Match employees to assignment labels using both department and manager. For this task two null components count as equal. Return employee ID and assignment label by employee ID.
SET search_path TO query_lab;

SELECT e.id,a.label FROM employees e JOIN assignments a
ON e.department_id IS NOT DISTINCT FROM a.department_id
AND e.manager_id IS NOT DISTINCT FROM a.manager_id ORDER BY e.id;
