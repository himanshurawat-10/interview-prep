-- Traverse a cyclic graph without looping forever
-- From node1, return each reachable node once with minimum edge depth, including root1 at depth0. Edges include the cycle1→2→3→1. Sort depth then node.
SET search_path TO query_lab;

WITH RECURSIVE walk(node_id,depth,path) AS (
 SELECT 1,0,ARRAY[1]
 UNION ALL SELECT e.child_id,w.depth+1,w.path||e.child_id FROM walk w JOIN graph_edges e ON e.parent_id=w.node_id WHERE NOT e.child_id=ANY(w.path)
)
SELECT node_id,min(depth) AS depth FROM walk GROUP BY node_id ORDER BY depth,node_id;
