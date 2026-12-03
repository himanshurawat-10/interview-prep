-- Both sessions: BEGIN ISOLATION LEVEL SERIALIZABLE;
SELECT count(*) FROM query_lab.doctors WHERE on_call;
-- Both read2 before either writes.
-- A: UPDATE query_lab.doctors SET on_call=false WHERE id=1; COMMIT;
-- B: UPDATE query_lab.doctors SET on_call=false WHERE id=2; COMMIT;
-- One transaction may fail at update or commit with40001; ROLLBACK and retry the entire business operation.
