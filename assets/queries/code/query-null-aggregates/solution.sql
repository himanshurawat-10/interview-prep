-- Distinguish row counts, known values and imputed zeros
-- For scores 10, null and 20, return all_rows, known_scores, average_known and average_with_zero. The last measure explicitly treats a missing score as zero.
SET search_path TO query_lab;

SELECT count(*) AS all_rows,count(score) AS known_scores,avg(score) AS average_known,avg(coalesce(score,0)) AS average_with_zero FROM scores;
