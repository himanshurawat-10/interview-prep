-- Avoid integer truncation in aggregate arithmetic
-- Return the average recorded payment using both truncated integer division and correctly rounded decimal division. Label columns integer_average and decimal_average; the difference is intentional.
SET search_path TO query_lab;

SELECT sum(amount)::integer/count(*)::integer AS integer_average,round(sum(amount)/count(*),2) AS decimal_average FROM payments;
