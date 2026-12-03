SELECT c.id,o.id AS order_id,n.id AS note_id FROM query_lab.customers c LEFT JOIN query_lab.orders o ON o.customer_id=c.id LEFT JOIN query_lab.notes n ON n.customer_id=c.id ORDER BY c.id,o.id,n.id;
