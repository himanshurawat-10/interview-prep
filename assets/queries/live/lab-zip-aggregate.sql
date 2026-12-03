WITH q(position,quantity) AS (VALUES(1,2),(2,3),(3,99)),p(position,price) AS (VALUES(1,10),(2,5)) SELECT count(*) AS pairs,sum(quantity*price) AS total FROM q JOIN p USING(position);
