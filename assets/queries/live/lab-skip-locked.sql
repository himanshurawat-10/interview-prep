-- Run in two sessions, keeping A open while B claims.
-- A: BEGIN;
SELECT id FROM query_lab.jobs WHERE status='ready' ORDER BY id FOR UPDATE SKIP LOCKED LIMIT 1;
-- A: UPDATE query_lab.jobs SET status='claimed' WHERE id=<returned id>;
-- B: BEGIN; run the same SELECT and UPDATE; COMMIT;
-- A: COMMIT;
