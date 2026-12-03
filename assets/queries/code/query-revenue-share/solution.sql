-- Calculate percentages without integer division
-- Return every customer’s percentage of total paid revenue, rounded to two decimal places. Customers with no paid revenue get zero; use zero if the overall paid revenue is zero.
SET search_path TO query_lab;

WITH t AS (SELECT c.id,coalesce(sum(o.total),0) AS revenue FROM customers c
 LEFT JOIN orders o ON o.customer_id=c.id AND o.status='paid' GROUP BY c.id)
SELECT id,coalesce(round(100.0*revenue/nullif(sum(revenue) OVER (),0),2),0) AS percent FROM t ORDER BY id;
