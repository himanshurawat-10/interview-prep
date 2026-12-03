-- Compare monthly revenue with the previous month
-- For each observed paid-revenue month, return revenue and percentage change versus the previous observed month. The first month and a zero-denominator comparison produce null. Round to two decimals.
SET search_path TO query_lab;

WITH monthly AS (SELECT date_trunc('month',ordered_on)::date AS month,sum(total) AS revenue FROM orders WHERE status='paid' GROUP BY 1),
r AS (SELECT *,lag(revenue) OVER (ORDER BY month) AS previous FROM monthly)
SELECT to_char(month,'YYYY-MM') AS month,revenue,round(100.0*(revenue-previous)/nullif(previous,0),2) AS percent_change FROM r ORDER BY month;
