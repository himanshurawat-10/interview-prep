-- Seek after a composite cursor
-- Paid orders are sorted by total descending, then ID ascending. After cursor(total120, ID105), return the next two rows with ID and total. Treat the cursor as the last previously returned ordering key.
SET search_path TO query_lab;

SELECT id,total FROM orders WHERE status='paid' AND (total<120 OR (total=120 AND id>105)) ORDER BY total DESC,id ASC LIMIT 2;
