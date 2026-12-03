-- Sort with a tie-breaker before pagination
-- Sort all employees by salary descending and then ID ascending. Skip two rows and return the next three, including salary.
SET search_path TO query_lab;

SELECT id, name, salary FROM employees ORDER BY salary DESC, id ASC OFFSET 2 LIMIT 3;
