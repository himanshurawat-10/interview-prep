-- Find customers who have never ordered
-- List customers with no order of any status. A customer whose only order is cancelled still counts as having ordered.
SET search_path TO query_lab;

SELECT c.id,c.name FROM customers c WHERE NOT EXISTS (SELECT 1 FROM orders o WHERE o.customer_id=c.id) ORDER BY c.id;
