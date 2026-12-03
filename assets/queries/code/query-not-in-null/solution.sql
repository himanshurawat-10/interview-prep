-- Repair the NULL trap in NOT IN
-- Return IDs with a known score absent from the exclusion list[10,NULL]. Treat null as missing and exclude missing source scores. Show why NOT EXISTS is safer than raw NOT IN for this contract.
SET search_path TO query_lab;

WITH excluded(score) AS (VALUES (10::numeric),(NULL::numeric)) SELECT s.id FROM scores s WHERE s.score IS NOT NULL AND NOT EXISTS (SELECT 1 FROM excluded x WHERE x.score=s.score) ORDER BY s.id;
