-- Filter on a JSON scalar value
-- Return IDs and city values for profiles whose JSON city is exactly London. The fixture guarantees a string city property; sort by ID.
SET search_path TO query_lab;

SELECT id,payload->>'city' AS city FROM profiles WHERE payload->>'city'='London' ORDER BY id;
