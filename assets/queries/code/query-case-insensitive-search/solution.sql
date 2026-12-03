-- Define case-insensitive search semantics
-- Return employees whose name contains the letter a without case sensitivity. The fixture names are ASCII; sort by ID.
SET search_path TO query_lab;

SELECT id,name FROM employees WHERE name ILIKE '%a%' ORDER BY id;
