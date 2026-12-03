-- Compare UNION with UNION ALL and Concat
-- Combine customer IDs with prospect IDs. Return each ID with its bag occurrence count and set occurrence count. Sort by ID; a set contains an ID once even if it occurs in both sources.
SET search_path TO query_lab;

WITH bag AS (SELECT id FROM customers UNION ALL SELECT id FROM prospects),
s AS (SELECT id FROM customers UNION SELECT id FROM prospects)
SELECT id,count(*) AS bag_count,(SELECT count(*) FROM s WHERE s.id=b.id) AS set_count FROM bag b GROUP BY id ORDER BY id;
