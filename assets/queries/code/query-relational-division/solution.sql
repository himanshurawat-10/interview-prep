-- Find customers who bought every required product
-- Return customers who bought both required products 1 and 2 in paid orders. The products can be in different orders. Ignore cancelled or pending purchases.
SET search_path TO query_lab;

SELECT c.id,c.name FROM customers c
WHERE NOT EXISTS (
 SELECT 1 FROM products p WHERE p.id IN (1,2) AND NOT EXISTS (
  SELECT 1 FROM orders o JOIN order_lines l ON l.order_id=o.id
  WHERE o.customer_id=c.id AND o.status='paid' AND l.product_id=p.id
 )) ORDER BY c.id;
