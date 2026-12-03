-- Compare ROW_NUMBER, RANK and DENSE_RANK
-- Rank all employees by salary descending. Return ID, unique row position with ID tie-breaker, salary rank with gaps and dense salary rank. Display by salary descending then ID.
SET search_path TO query_lab;

SELECT id,row_number() OVER (ORDER BY salary DESC,id) AS position,
rank() OVER (ORDER BY salary DESC) AS salary_rank,dense_rank() OVER (ORDER BY salary DESC) AS dense_rank
FROM employees ORDER BY salary DESC,id;
