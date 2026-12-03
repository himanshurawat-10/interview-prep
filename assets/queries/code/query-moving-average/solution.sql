-- Calculate a three-order moving average
-- For paid orders sorted by date and ID, return the average of the current and up to two previous paid orders. Use available rows near the beginning; round to two decimals.
SET search_path TO query_lab;

SELECT id,round(avg(total) OVER (ORDER BY ordered_on,id ROWS BETWEEN 2 PRECEDING AND CURRENT ROW),2) AS moving_average
FROM orders WHERE status='paid' ORDER BY ordered_on,id;
