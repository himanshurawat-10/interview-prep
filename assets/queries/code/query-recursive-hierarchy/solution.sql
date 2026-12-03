-- Traverse a management hierarchy
-- Return every direct or indirect report of employee1, excluding employee1. Show employee ID, name and depth, where direct reports have depth1. Assume manager links are acyclic.
SET search_path TO query_lab;

WITH RECURSIVE reports AS (
 SELECT id,name,1 AS depth FROM employees WHERE manager_id=1
 UNION ALL
 SELECT e.id,e.name,r.depth+1 FROM employees e JOIN reports r ON e.manager_id=r.id
)
SELECT id,name,depth FROM reports ORDER BY depth,id;
