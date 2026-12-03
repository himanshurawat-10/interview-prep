-- Find members of both sets
-- Return customer IDs with at least one paid order and at least one cancelled order, without duplicate IDs.
SET search_path TO query_lab;

SELECT customer_id FROM orders WHERE status='paid' INTERSECT SELECT customer_id FROM orders WHERE status='cancelled' ORDER BY customer_id;
