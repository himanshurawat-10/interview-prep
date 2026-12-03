WITH v(name) AS (VALUES('SQL'),('sql'),('C#')) SELECT count(DISTINCT name COLLATE "C") AS exact,count(DISTINCT lower(name) COLLATE "C") AS ascii_folded FROM v;
