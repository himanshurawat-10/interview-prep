-- Flatten JSON arrays into related rows
-- Expand each profile’s skills JSON array into rows(profile_id, skill). An empty array produces no row. Sort by profile ID and ordinal skill text.
SET search_path TO query_lab;

SELECT p.id AS profile_id,s.skill FROM profiles p
CROSS JOIN LATERAL jsonb_array_elements_text(p.payload->'skills') AS s(skill)
ORDER BY p.id,s.skill COLLATE "C";
