-- Find the first order that crosses a cumulative threshold
-- For each customer whose paid revenue reaches150, return the first paid order where their cumulative total becomes at least150. Sort each history by date then ID and output customer ID, order ID and cumulative total.
SET search_path TO query_lab;

WITH running AS (SELECT *,sum(total) OVER
 (PARTITION BY customer_id ORDER BY ordered_on,id ROWS UNBOUNDED PRECEDING) AS cumulative
 FROM orders WHERE status='paid'),
eligible AS (SELECT *,row_number() OVER (PARTITION BY customer_id ORDER BY ordered_on,id) AS position FROM running WHERE cumulative>=150)
SELECT customer_id,id,cumulative FROM eligible WHERE position=1 ORDER BY customer_id;
