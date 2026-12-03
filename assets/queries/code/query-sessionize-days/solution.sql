-- Split activity into contiguous-day sessions
-- For each user, split distinct login dates whenever the gap exceeds one day. Return every session’s start, end and number of active days, ordered by user and start.
SET search_path TO query_lab;

WITH days AS (SELECT DISTINCT user_id,login_on FROM logins),
marked AS (SELECT *,CASE WHEN lag(login_on) OVER (PARTITION BY user_id ORDER BY login_on)=login_on-1 THEN 0 ELSE 1 END AS new_session FROM days),
numbered AS (SELECT *,sum(new_session) OVER (PARTITION BY user_id ORDER BY login_on ROWS UNBOUNDED PRECEDING) AS session FROM marked)
SELECT user_id,min(login_on)::text AS starts_on,max(login_on)::text AS ends_on,count(*) AS days
FROM numbered GROUP BY user_id,session ORDER BY user_id,min(login_on);
