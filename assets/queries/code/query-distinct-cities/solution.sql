-- Find distinct values with explicit ordering
-- Return each customer city once, sorted by ordinal text order. Treat the stored spelling as the value; do not normalize case.
SET search_path TO query_lab;

SELECT DISTINCT city COLLATE "C" AS city FROM customers ORDER BY city COLLATE "C";
