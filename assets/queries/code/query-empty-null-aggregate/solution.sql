-- Make empty nullable-aggregate policies explicit
-- Consider only score row2, whose value is null. Return SQL-style sum, LINQ-style nullable sum and nullable average. Preserve the semantic difference: SQL SUM is null, Enumerable.Sum is zero, and both nullable averages are null.
SET search_path TO query_lab;

SELECT sum(score) AS sql_sum,coalesce(sum(score),0) AS linq_sum,avg(score) AS average FROM scores WHERE id=2;
