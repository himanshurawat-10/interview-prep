-- Count distinct purchases while preserving empty customers
-- For every customer, count distinct product IDs bought in paid orders. Repeated purchases of a product count once; customers without paid purchases receive zero.
SET search_path TO query_lab;

SELECT c.id,count(DISTINCT l.product_id) AS products
FROM customers c LEFT JOIN orders o ON o.customer_id=c.id AND o.status='paid'
LEFT JOIN order_lines l ON l.order_id=o.id GROUP BY c.id ORDER BY c.id;
