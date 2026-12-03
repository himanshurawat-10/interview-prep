WITH v(value) AS (VALUES(7),(7)) SELECT min(value) AS first_value,count(*) AS matching_rows FROM v;
