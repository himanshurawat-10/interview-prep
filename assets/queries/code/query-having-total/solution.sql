-- Filter groups with HAVING
-- Return customer IDs whose paid-order revenue is at least 200, along with that revenue. Ignore all other order statuses.
SET search_path TO query_lab;

SELECT customer_id,sum(total) AS revenue FROM orders WHERE status='paid' GROUP BY customer_id HAVING sum(total)>=200 ORDER BY customer_id;
