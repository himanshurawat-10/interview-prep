-- Query a 25-hour business day across daylight saving
-- Return event IDs on November1,2026 in America/New_York. The fall-back day lasts25 hours. Bind the corresponding UTC interval [2026-11-01T04:00Z,2026-11-02T05:00Z). Sort event time then ID.
SET search_path TO query_lab;

SELECT id FROM timestamp_events WHERE occurred_at>=timestamptz '2026-11-01 04:00:00+00' AND occurred_at<timestamptz '2026-11-02 05:00:00+00' ORDER BY occurred_at,id;
