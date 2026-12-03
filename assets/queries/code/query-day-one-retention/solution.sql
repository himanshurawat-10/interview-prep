-- Check return on the day after first activity
-- For each user, return their first login date and whether they logged in exactly one calendar day later. Later returns do not count as day-one retention.
SET search_path TO query_lab;

WITH firsts AS (SELECT user_id,min(login_on) AS first_date FROM logins GROUP BY user_id)
SELECT f.user_id,f.first_date::text AS first_date,EXISTS (SELECT 1 FROM logins l WHERE l.user_id=f.user_id AND l.login_on=f.first_date+1) AS retained
FROM firsts f ORDER BY f.user_id;
