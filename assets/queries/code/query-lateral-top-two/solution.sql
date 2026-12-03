-- Use a bounded lateral subquery per parent
-- Return every customer with their latest up to two order IDs. Include an unmatched null row for a customer with none. Sort customer ascending, then order recency descending.
SET search_path TO query_lab;

SELECT c.id AS customer_id,o.id AS order_id FROM customers c
LEFT JOIN LATERAL (SELECT id,ordered_on FROM orders o WHERE o.customer_id=c.id ORDER BY ordered_on DESC,id DESC LIMIT 2) o ON true
ORDER BY c.id,o.ordered_on DESC,o.id DESC;
