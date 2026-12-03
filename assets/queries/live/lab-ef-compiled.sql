SELECT customer_id,id FROM query_lab.orders WHERE status='paid' AND customer_id IN(1,3) ORDER BY customer_id,id;
