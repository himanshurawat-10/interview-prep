-- Filter rows and select only needed columns
-- Return the ID and name of every employee earning at least 100. Sort by employee ID. Salaries use arbitrary monetary units.
SET search_path TO query_lab;

SELECT id, name FROM employees WHERE salary >= 100 ORDER BY id;
