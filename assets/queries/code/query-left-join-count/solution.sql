-- Preserve customers with zero orders
-- Return every customer ID and their total order count, including all statuses and customers with no orders. Sort by customer ID.
SET search_path TO query_lab;

SELECT c.id,count(o.id) AS order_count FROM customers c LEFT JOIN orders o ON o.customer_id=c.id GROUP BY c.id ORDER BY c.id;
