WITH original(v) AS (VALUES(1),(2),(3)),changed AS (SELECT v FROM original UNION ALL SELECT 4)
SELECT 'deferred_after_change' AS stage,v FROM changed WHERE v>=2
UNION ALL SELECT 'snapshot_before_change',v FROM original WHERE v>=2 ORDER BY stage,v;
