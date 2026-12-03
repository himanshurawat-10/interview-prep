-- Choose first and last values over a full partition
-- For each non-null department, return the IDs of its earliest and latest hires. Break same-date ties by ID ascending and use the full department partition.
SET search_path TO query_lab;

SELECT DISTINCT department_id,
 first_value(id) OVER w AS first_hire,
 last_value(id) OVER w AS last_hire
FROM employees WHERE department_id IS NOT NULL
WINDOW w AS (PARTITION BY department_id ORDER BY hired_on,id
 ROWS BETWEEN UNBOUNDED PRECEDING AND UNBOUNDED FOLLOWING)
ORDER BY department_id;
