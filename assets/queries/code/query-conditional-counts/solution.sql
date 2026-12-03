-- Calculate several conditional counts in one result
-- Return every customer with separate paid, pending and cancelled order counts. Include zero counts and sort by customer ID.
SET search_path TO query_lab;

SELECT c.id,count(o.id) FILTER (WHERE o.status='paid') AS paid,
 count(o.id) FILTER (WHERE o.status='pending') AS pending,
 count(o.id) FILTER (WHERE o.status='cancelled') AS cancelled
FROM customers c LEFT JOIN orders o ON o.customer_id=c.id GROUP BY c.id ORDER BY c.id;
