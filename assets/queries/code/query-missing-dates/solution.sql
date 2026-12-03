-- Find gaps inside each user’s activity range
-- For each user, list missing calendar dates strictly between or at their first and last observed login dates. Return user ID and missing date; deduplicate observed logins.
SET search_path TO query_lab;

WITH bounds AS (SELECT user_id,min(login_on) AS first_date,max(login_on) AS last_date FROM logins GROUP BY user_id)
SELECT b.user_id,d.day::date::text AS missing_date FROM bounds b
CROSS JOIN LATERAL generate_series(b.first_date::timestamp,b.last_date::timestamp,interval '1 day') AS d(day)
WHERE NOT EXISTS (SELECT 1 FROM logins l WHERE l.user_id=b.user_id AND l.login_on=d.day::date)
ORDER BY b.user_id,d.day;
