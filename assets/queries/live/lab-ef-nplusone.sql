SELECT c.id,count(o.id) AS orders FROM query_lab.customers c LEFT JOIN query_lab.orders o ON o.customer_id=c.id GROUP BY c.id ORDER BY c.id;
