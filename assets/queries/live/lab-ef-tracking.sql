SELECT o.id,o.customer_id,c.name FROM query_lab.orders o JOIN query_lab.customers c ON c.id=o.customer_id WHERE o.customer_id=1 ORDER BY o.id;
