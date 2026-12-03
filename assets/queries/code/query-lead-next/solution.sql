-- Find the next order date in each customer history
-- For every order, return customer ID, order ID and that customer’s next order date, regardless of status. Use null for the last order. Order each history by date then ID.
SET search_path TO query_lab;

SELECT customer_id,id,to_char(lead(ordered_on) OVER
 (PARTITION BY customer_id ORDER BY ordered_on,id),'YYYY-MM-DD') AS next_date
FROM orders ORDER BY customer_id,ordered_on,id;
