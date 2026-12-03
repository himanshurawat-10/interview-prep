-- Compose optional filters over a customer summary
-- Return customers with paid revenue at least100, optionally restricted to a city. For this run the city parameter is null, meaning all cities. Return ID, name and revenue by ID.
SET search_path TO query_lab;

WITH params(city,min_revenue) AS (VALUES (NULL::text,100::numeric)),
totals AS (SELECT c.id,c.name,c.city,coalesce(sum(o.total),0) AS revenue FROM customers c
 LEFT JOIN orders o ON o.customer_id=c.id AND o.status='paid' GROUP BY c.id,c.name,c.city)
SELECT t.id,t.name,t.revenue FROM totals t CROSS JOIN params p
WHERE (p.city IS NULL OR t.city=p.city) AND t.revenue>=p.min_revenue ORDER BY t.id;
