-- Explain All on an empty child collection
-- Return customers for whom every existing order is paid. Include customers with no orders because the universal condition is vacuously true. Also return whether the customer has any order.
SET search_path TO query_lab;

SELECT c.id,EXISTS(SELECT 1 FROM orders o WHERE o.customer_id=c.id) AS has_orders FROM customers c WHERE NOT EXISTS(SELECT 1 FROM orders o WHERE o.customer_id=c.id AND o.status<>'paid') ORDER BY c.id;
