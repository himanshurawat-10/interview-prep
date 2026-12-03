-- Use set difference without null-sensitive NOT IN
-- Return customer IDs that have a paid order but have no cancelled order. Deduplicate customer IDs and sort ascending.
SET search_path TO query_lab;

SELECT customer_id FROM orders WHERE status='paid' EXCEPT SELECT customer_id FROM orders WHERE status='cancelled' ORDER BY customer_id;
