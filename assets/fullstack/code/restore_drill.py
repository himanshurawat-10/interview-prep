"""Run only against two NEW disposable databases on a private PostgreSQL server.
Requires PGHOST, PGPORT, PGUSER, PGPASSWORD and PG_BIN in the environment.
Never reuse a production database name. No database is dropped automatically.
"""
import json,os,subprocess,tempfile,uuid
from pathlib import Path

# BEGIN design-recovery
def restore_drill():
    bin=Path(os.environ['PG_BIN']);suffix='.exe' if os.name=='nt' else ''
    source='kh_restore_source_'+uuid.uuid4().hex[:12]
    restored='kh_restore_target_'+uuid.uuid4().hex[:12]
    def command(tool,*args):
        return subprocess.run([str(bin/(tool+suffix)),*args],check=True,
            capture_output=True,text=True,timeout=90).stdout.strip()
    def sql(database,text):
        return command('psql','-X','-A','-t','-v','ON_ERROR_STOP=1','-d',database,'-c',text)
    command('createdb',source);command('createdb',restored)
    sql(source,'CREATE TABLE payments(id int PRIMARY KEY,amount int NOT NULL);'
        'INSERT INTO payments VALUES(1,100),(2,200),(3,300)')
    with tempfile.TemporaryDirectory(prefix='kh-restore-') as work:
        archive=str(Path(work)/'backup.dump')
        command('pg_dump','-Fc','-d',source,'-f',archive)
        # This committed row is AFTER the logical backup recovery point.
        sql(source,'INSERT INTO payments VALUES(4,400)')
        command('pg_restore','--exit-on-error','-d',restored,archive)
        before=sql(restored,"SELECT string_agg(id||':'||amount,',' ORDER BY id) FROM payments")
        return {'restored_rows':int(sql(restored,'SELECT count(*) FROM payments')),
            'restored_total':int(sql(restored,'SELECT sum(amount) FROM payments')),
            'source_rows_after_backup':int(sql(source,'SELECT count(*) FROM payments')),
            'restored_contents':before,'post_backup_row_present':
                int(sql(restored,'SELECT count(*) FROM payments WHERE id=4'))>0}
# END design-recovery

if __name__=='__main__':print(json.dumps(restore_drill(),indent=2))
