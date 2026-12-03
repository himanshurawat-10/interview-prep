-- Find consecutive-day login streaks
-- Return each login streak lasting at least three consecutive distinct days, with user ID, start date, end date and day count. Duplicate logins on one day count once.
SET search_path TO query_lab;

WITH days AS (SELECT DISTINCT user_id,login_on FROM logins),
tagged AS (SELECT *,login_on-(row_number() OVER (PARTITION BY user_id ORDER BY login_on))::int AS island FROM days)
SELECT user_id,min(login_on)::text AS starts_on,max(login_on)::text AS ends_on,count(*) AS days
FROM tagged GROUP BY user_id,island HAVING count(*)>=3 ORDER BY user_id,min(login_on);
