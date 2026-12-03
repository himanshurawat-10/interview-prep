-- Choose first-per-key with explicit source ordering
-- Return the latest order ID per customer, using date descending then ID descending. Compare PostgreSQL DISTINCT ON with ordered local LINQ DistinctBy; display by customer ID.
SET search_path TO query_lab;

SELECT DISTINCT ON (customer_id) customer_id,id FROM orders ORDER BY customer_id,ordered_on DESC,id DESC;
