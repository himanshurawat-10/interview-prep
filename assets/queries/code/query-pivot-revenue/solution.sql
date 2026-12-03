-- Pivot monthly revenue into fixed columns
-- For every customer, return paid revenue in January and February 2026 as separate columns jan and feb. Missing revenue is zero.
SET search_path TO query_lab;

SELECT c.id,
 coalesce(sum(o.total) FILTER (WHERE o.ordered_on>=DATE '2026-01-01' AND o.ordered_on<DATE '2026-02-01'),0) AS jan,
 coalesce(sum(o.total) FILTER (WHERE o.ordered_on>=DATE '2026-02-01' AND o.ordered_on<DATE '2026-03-01'),0) AS feb
FROM customers c LEFT JOIN orders o ON o.customer_id=c.id AND o.status='paid'
GROUP BY c.id ORDER BY c.id;
