-- Include dates with no sales
-- For January 1 through January 5 inclusive, return each date and its paid revenue, using zero on dates with no paid orders.
SET search_path TO query_lab;

WITH calendar AS (SELECT d::date AS day FROM generate_series(timestamp '2026-01-01',timestamp '2026-01-05',interval '1 day') d),
daily AS (SELECT ordered_on,sum(total) AS revenue FROM orders WHERE status='paid' GROUP BY ordered_on)
SELECT c.day::text AS day,coalesce(d.revenue,0) AS revenue FROM calendar c
LEFT JOIN daily d ON d.ordered_on=c.day ORDER BY c.day;
