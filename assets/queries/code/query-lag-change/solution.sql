-- Compare each paid order with its predecessor
-- For each paid order, show the previous paid order’s total for that customer and the difference current minus previous. The first paid order has null previous and change values.
SET search_path TO query_lab;

WITH r AS (SELECT id,customer_id,ordered_on,total,
 lag(total) OVER (PARTITION BY customer_id ORDER BY ordered_on,id) AS previous
 FROM orders WHERE status='paid')
SELECT customer_id,id,previous,total-previous AS change FROM r ORDER BY customer_id,ordered_on,id;
