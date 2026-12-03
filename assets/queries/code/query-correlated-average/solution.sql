-- Use a correlated scalar aggregate correctly
-- Return paid orders exceeding the average paid order total for their own customer. Return ID,total and customer average, sorted by ID.
SET search_path TO query_lab;

SELECT o.id,o.total,(SELECT avg(x.total) FROM orders x WHERE x.customer_id=o.customer_id AND x.status='paid') AS average FROM orders o WHERE o.status='paid' AND o.total>(SELECT avg(x.total) FROM orders x WHERE x.customer_id=o.customer_id AND x.status='paid') ORDER BY o.id;
