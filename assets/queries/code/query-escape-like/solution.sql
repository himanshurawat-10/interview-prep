-- Treat a wildcard character as literal input
-- Find labels beginning with the literal case-sensitive prefix rate_. The underscore is data, not a one-character wildcard. Ignore null labels.
SET search_path TO query_lab;

SELECT id,text FROM labels WHERE text LIKE 'rate!_%' ESCAPE '!' ORDER BY id;
