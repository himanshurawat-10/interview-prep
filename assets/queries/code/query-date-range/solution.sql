-- Use a half-open date range
-- Return paid orders from January 2026, using an inclusive January 1 start and exclusive February 1 end. Sort by date, then ID.
SET search_path TO query_lab;

SELECT id, ordered_on::text AS ordered_on, total FROM orders
WHERE status='paid' AND ordered_on >= DATE '2026-01-01' AND ordered_on < DATE '2026-02-01'
ORDER BY ordered_on, id;
