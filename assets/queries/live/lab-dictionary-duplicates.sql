WITH v(key,value) AS (VALUES('A',10),('A',20)) SELECT key,count(*) AS occurrences,max(value) AS chosen_maximum FROM v GROUP BY key;
