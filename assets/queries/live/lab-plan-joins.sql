EXPLAIN (ANALYZE,BUFFERS) SELECT o.id FROM query_lab.plan_orders o JOIN query_lab.plan_customers c ON c.id=o.customer_id WHERE o.id<=100;
