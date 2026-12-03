-- Group paid revenue by calendar month
-- Return paid revenue by calendar month, using YYYY-MM labels. Include only months with paid orders, in ascending month order.
SET search_path TO query_lab;

SELECT to_char(ordered_on,'YYYY-MM') AS month,sum(total) AS revenue FROM orders WHERE status='paid' GROUP BY to_char(ordered_on,'YYYY-MM') ORDER BY month;
