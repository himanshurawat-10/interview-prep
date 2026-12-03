-- Pre-aggregate independent one-to-many relationships
-- For every order, return its line-value total and recorded payment total. Preserve orders with no payment and use zero for their paid total. Avoid multiplying lines by payments.
SET search_path TO query_lab;

WITH line_totals AS (
 SELECT order_id,sum(quantity*unit_price) AS line_total FROM order_lines GROUP BY order_id
), payment_totals AS (
 SELECT order_id,sum(amount) AS paid_total FROM payments GROUP BY order_id
)
SELECT o.id,coalesce(l.line_total,0) AS line_total,coalesce(p.paid_total,0) AS paid_total
FROM orders o LEFT JOIN line_totals l ON l.order_id=o.id
LEFT JOIN payment_totals p ON p.order_id=o.id ORDER BY o.id;
