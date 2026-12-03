import json,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/'devops'))
from check_policies import run

actual=run()
expected=json.loads((ROOT/'expected_devops.json').read_text())
expected.pop('devops-container')  # Compilation/static recipe are checked separately.
assert actual==expected,(actual,expected)
print('4 DevOps executable policy fixtures passed; run external linters separately.')
