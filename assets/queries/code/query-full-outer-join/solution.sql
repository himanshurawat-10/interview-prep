-- Preserve unmatched rows from both sources
-- Reconcile customers with prospects by ID. Return every ID present in either source, plus the name from each side; use null for a missing side. Sort by ID.
SET search_path TO query_lab;

SELECT coalesce(c.id,p.id) AS id,c.name AS customer,p.name AS prospect FROM customers c FULL OUTER JOIN prospects p ON p.id=c.id ORDER BY id;
