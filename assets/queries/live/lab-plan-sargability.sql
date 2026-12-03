EXPLAIN (ANALYZE,BUFFERS) SELECT id FROM query_lab.plan_orders WHERE date_trunc('day',created_at)=timestamp '2026-01-02';
EXPLAIN (ANALYZE,BUFFERS) SELECT id FROM query_lab.plan_orders WHERE created_at>=timestamp '2026-01-02' AND created_at<timestamp '2026-01-03';
