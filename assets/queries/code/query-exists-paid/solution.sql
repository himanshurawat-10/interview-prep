-- Use EXISTS or Any for existence
-- Return the customers with at least one paid order. Each customer appears once, regardless of how many paid orders exist.
SET search_path TO query_lab;

SELECT c.id,c.name FROM customers c WHERE EXISTS (SELECT 1 FROM orders o WHERE o.customer_id=c.id AND o.status='paid') ORDER BY c.id;
