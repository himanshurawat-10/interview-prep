-- Find overlapping half-open intervals
-- Find overlapping subscription pairs for the same customer. Intervals are [starts_on, ends_on), so touching endpoints do not overlap. Return each pair once with lower ID first.
SET search_path TO query_lab;

SELECT a.id AS first_id,b.id AS second_id FROM subscriptions a JOIN subscriptions b
ON a.customer_id=b.customer_id AND a.id<b.id
AND a.starts_on<b.ends_on AND b.starts_on<a.ends_on ORDER BY a.id,b.id;
