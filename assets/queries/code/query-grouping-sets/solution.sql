-- Produce detail totals and a grand total
-- Return paid revenue per customer plus one grand-total row. Use level customer or total, a nullable customer ID, and revenue. Put the total last.
SET search_path TO query_lab;

SELECT CASE WHEN grouping(customer_id)=1 THEN 'total' ELSE 'customer' END AS level,
customer_id,sum(total) AS revenue FROM orders WHERE status='paid'
GROUP BY GROUPING SETS ((customer_id),()) ORDER BY grouping(customer_id),customer_id;
