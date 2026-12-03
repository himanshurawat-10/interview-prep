"""Run the complete .NET fixture and assert independent expected results."""
import json,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parent


def main():
    result=subprocess.run(['dotnet','run','--project',str(ROOT/'dotnet/FullStackLabs.csproj'),'--configuration','Release'],capture_output=True,text=True,timeout=180)
    assert result.returncode==0,result.stdout+result.stderr
    line=next(x for x in result.stdout.splitlines() if x.startswith('KH_RESULTS:'))
    actual=json.loads(line.removeprefix('KH_RESULTS:'))
    expected=json.loads((ROOT/'expected_dotnet.json').read_text())
    assert actual==expected,dict(actual=actual,expected=expected)
    print(f'{len(expected)} .NET cases passed.')


if __name__=='__main__':main()
