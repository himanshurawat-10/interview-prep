-- Construct an intentional Cartesian product
-- Generate all customer-product pairs for customers1,2 and products1,2, regardless of whether any purchase exists. Sort customer then product.
SET search_path TO query_lab;

SELECT c.id AS customer_id,p.id AS product_id FROM customers c CROSS JOIN products p WHERE c.id<=2 AND p.id<=2 ORDER BY c.id,p.id;
