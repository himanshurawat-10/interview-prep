-- Distinguish blank strings and missing text
-- Return IDs whose text is null, empty or consists only of ordinary ASCII spaces. Sort by ID. This exercise deliberately uses ASCII spaces rather than every Unicode whitespace character.
SET search_path TO query_lab;

SELECT id FROM labels WHERE nullif(trim(text),'') IS NULL ORDER BY id;
