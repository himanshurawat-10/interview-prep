-- Build monthly subtotals and an overall total
-- For paid orders, return customer-month revenues, month subtotals and an overall total. Columns are month, nullable customer ID, level and revenue. Sort month, detail IDs, then each subtotal; overall total last.
SET search_path TO query_lab;

WITH p AS (SELECT to_char(ordered_on,'YYYY-MM') AS month,customer_id,total FROM orders WHERE status='paid')
SELECT month,customer_id,CASE WHEN grouping(month)=1 THEN 'total' WHEN grouping(customer_id)=1 THEN 'month' ELSE 'customer' END AS level,sum(total) AS revenue
FROM p GROUP BY ROLLUP(month,customer_id) ORDER BY month NULLS LAST,grouping(customer_id),customer_id;
