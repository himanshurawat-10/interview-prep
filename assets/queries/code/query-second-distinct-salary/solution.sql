-- Find the second highest distinct salary
-- Return the second highest distinct salary. Multiple employees at the same salary occupy one distinct position. If fewer than two distinct salaries exist, return no row.
SET search_path TO query_lab;

SELECT DISTINCT salary FROM employees ORDER BY salary DESC OFFSET 1 LIMIT 1;
