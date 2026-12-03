-- Choose a deterministic keeper for each email
-- Among employees with a non-null email, keep the newest hire for each lowercased email. Break same-date ties by larger ID. Return keeper ID, name and normalized email, sorted by ID. This is a read-only selection, not a deletion.
SET search_path TO query_lab;

WITH r AS (SELECT id,name,lower(email) AS email,row_number() OVER
 (PARTITION BY lower(email) ORDER BY hired_on DESC,id DESC) AS position
 FROM employees WHERE email IS NOT NULL)
SELECT id,name,email FROM r WHERE position=1 ORDER BY id;
