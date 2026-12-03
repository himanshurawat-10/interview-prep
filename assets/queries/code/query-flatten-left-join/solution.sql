-- Flatten a left join with DefaultIfEmpty
-- List every customer with each of their order IDs, including all statuses. A customer with no order still gets one row with null order ID. Sort customer then order.
SET search_path TO query_lab;

SELECT c.id AS customer_id,o.id AS order_id FROM customers c LEFT JOIN orders o ON o.customer_id=c.id ORDER BY c.id,o.id;
