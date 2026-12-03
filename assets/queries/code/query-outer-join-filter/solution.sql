-- Filter a joined child without losing empty parents
-- Return every customer and their count of paid orders. Keep customers with no paid orders, including customers with only cancelled orders.
SET search_path TO query_lab;

SELECT c.id,count(o.id) AS paid_orders FROM customers c LEFT JOIN orders o ON o.customer_id=c.id AND o.status='paid' GROUP BY c.id ORDER BY c.id;
