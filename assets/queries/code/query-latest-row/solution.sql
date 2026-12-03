-- Choose one deterministic latest order per customer
-- Return the latest order for each customer who has any order, including all statuses. If dates tie, choose the larger order ID. Return customer ID, order ID, date and total.
SET search_path TO query_lab;

WITH r AS (SELECT *,row_number() OVER
 (PARTITION BY customer_id ORDER BY ordered_on DESC,id DESC) AS position FROM orders)
SELECT customer_id,id,ordered_on::text AS ordered_on,total FROM r WHERE position=1 ORDER BY customer_id;
