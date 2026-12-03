-- Calculate a deterministic row-by-row running total
-- For paid orders in date and ID order, return each order ID and the cumulative paid revenue through that exact row. Same-day orders must accumulate separately.
SET search_path TO query_lab;

SELECT id,sum(total) OVER (ORDER BY ordered_on,id ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS running
FROM orders WHERE status='paid' ORDER BY ordered_on,id;
